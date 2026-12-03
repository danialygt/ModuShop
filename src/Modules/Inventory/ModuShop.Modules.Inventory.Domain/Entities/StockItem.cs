using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Inventory.Domain.Events;

namespace ModuShop.Modules.Inventory.Domain.Entities;

public sealed class StockItem : AggregateRoot<Guid>
{
    private readonly List<StockReservation> _reservations = [];

    private StockItem()
    {
    }

    public Guid ProductId { get; private set; }
    public int QuantityOnHand { get; private set; }
    public int QuantityReserved { get; private set; }
    public int QuantityAvailable => QuantityOnHand - QuantityReserved;
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    public IReadOnlyCollection<StockReservation> Reservations => _reservations.AsReadOnly();

    public static StockItem Create(Guid productId, int initialQuantity)
    {
        if (productId == Guid.Empty)
            throw new DomainException("inventory.product_required", "ProductId is required.");
        if (initialQuantity < 0)
            throw new DomainException("inventory.invalid_quantity", "Initial quantity cannot be negative.");

        return new StockItem
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            QuantityOnHand = initialQuantity,
            QuantityReserved = 0
        };
    }

    public StockReservation Reserve(int quantity, Guid reservationId, Guid? orderId, DateTime? expiresAtUtc = null)
    {
        if (quantity <= 0)
            throw new DomainException("inventory.invalid_quantity", "Reservation quantity must be positive.");

        var existing = _reservations.FirstOrDefault(r => r.Id == reservationId);
        if (existing is not null)
        {
            // Idempotent: same reservation id returns existing active reservation.
            if (existing.Status == ReservationStatus.Active)
                return existing;
            throw new DomainException("inventory.reservation_not_active", "Reservation already finalized.");
        }

        if (QuantityAvailable < quantity)
            throw new DomainException("inventory.insufficient_stock", "Not enough stock available.");

        var reservation = StockReservation.Create(reservationId, Id, ProductId, quantity, orderId, expiresAtUtc);
        _reservations.Add(reservation);
        QuantityReserved += quantity;
        RaiseDomainEvent(new StockReservedDomainEvent(reservationId, ProductId, quantity, orderId));
        return reservation;
    }

    public void Release(Guid reservationId)
    {
        var reservation = RequireReservation(reservationId);
        if (reservation.Status != ReservationStatus.Active)
            return;

        reservation.MarkReleased();
        QuantityReserved -= reservation.Quantity;
        RaiseDomainEvent(new StockReleasedDomainEvent(reservationId, ProductId, reservation.Quantity));
    }

    public void Commit(Guid reservationId)
    {
        var reservation = RequireReservation(reservationId);
        if (reservation.Status == ReservationStatus.Committed)
            return;
        if (reservation.Status != ReservationStatus.Active)
            throw new DomainException("inventory.reservation_not_active", "Only active reservations can be committed.");

        reservation.MarkCommitted();
        QuantityReserved -= reservation.Quantity;
        QuantityOnHand -= reservation.Quantity;
        RaiseDomainEvent(new StockCommittedDomainEvent(reservationId, ProductId, reservation.Quantity));
    }

    public void Adjust(int newOnHand)
    {
        if (newOnHand < QuantityReserved)
            throw new DomainException("inventory.adjust_below_reserved", "On-hand cannot be below reserved quantity.");
        QuantityOnHand = newOnHand;
    }

    public void ExpireReservations(DateTime utcNow)
    {
        foreach (var reservation in _reservations.Where(r => r.Status == ReservationStatus.Active && r.ExpiresAtUtc <= utcNow).ToList())
            Release(reservation.Id);
    }

    private StockReservation RequireReservation(Guid reservationId)
        => _reservations.FirstOrDefault(r => r.Id == reservationId)
           ?? throw new DomainException("inventory.reservation_not_found", "Reservation not found.");
}

public enum ReservationStatus
{
    Active = 1,
    Released = 2,
    Committed = 3
}

public sealed class StockReservation : Entity<Guid>
{
    private StockReservation()
    {
    }

    public Guid StockItemId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public Guid? OrderId { get; private set; }
    public ReservationStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? ExpiresAtUtc { get; private set; }

    public static StockReservation Create(
        Guid reservationId,
        Guid stockItemId,
        Guid productId,
        int quantity,
        Guid? orderId,
        DateTime? expiresAtUtc)
    {
        return new StockReservation
        {
            Id = reservationId,
            StockItemId = stockItemId,
            ProductId = productId,
            Quantity = quantity,
            OrderId = orderId,
            Status = ReservationStatus.Active,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = expiresAtUtc ?? DateTime.UtcNow.AddMinutes(15)
        };
    }

    internal void MarkReleased() => Status = ReservationStatus.Released;
    internal void MarkCommitted() => Status = ReservationStatus.Committed;
}
