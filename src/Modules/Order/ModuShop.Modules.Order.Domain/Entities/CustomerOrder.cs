
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Order.Domain.Enums;
using ModuShop.Modules.Order.Domain.Events;

namespace ModuShop.Modules.Order.Domain.Entities;

public sealed class CustomerOrder : AggregateRoot<Guid>
{
    private readonly List<SellerOrderGroup> _sellerGroups = [];

    private CustomerOrder()
    {
        TotalAmount = Money.Zero();
    }

    public Guid CustomerId { get; private set; }
    public Guid? CartId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Money TotalAmount { get; private set; }
    public string? DiscountCode { get; private set; }
    public Money? DiscountAmount { get; private set; }
    public DateTime PlacedAtUtc { get; private set; }
    public DateTime? PaidAtUtc { get; private set; }
    public DateTime? ConfirmedAtUtc { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }
    public string? CancellationReason { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public IReadOnlyCollection<SellerOrderGroup> SellerGroups => _sellerGroups.AsReadOnly();
    public IReadOnlyCollection<OrderItem> Items => _sellerGroups.SelectMany(g => g.Items).ToList().AsReadOnly();

    public static CustomerOrder Place(
        Guid customerId,
        Guid? cartId,
        IEnumerable<OrderLineSnapshot> lines,
        string? discountCode = null,
        Money? discountAmount = null)
    {
        if (customerId == Guid.Empty)
            throw new DomainException("order.customer_required", "CustomerId is required.");

        var lineList = lines.ToList();
        if (lineList.Count == 0)
            throw new DomainException("order.empty", "Cannot place an order without items.");

        var currency = lineList[0].UnitPrice.Currency;
        var order = new CustomerOrder
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            CartId = cartId,
            Status = OrderStatus.PendingPayment,
            TotalAmount = Money.Zero(currency),
            DiscountCode = string.IsNullOrWhiteSpace(discountCode) ? null : discountCode.Trim().ToUpperInvariant(),
            DiscountAmount = discountAmount,
            PlacedAtUtc = DateTime.UtcNow
        };

        foreach (var line in lineList)
        {
            var group = order._sellerGroups.FirstOrDefault(g => g.SellerId == line.SellerId);
            if (group is null)
            {
                group = SellerOrderGroup.Create(order.Id, line.SellerId, currency);
                order._sellerGroups.Add(group);
            }

            group.AddItem(line.ProductId, line.ProductName, line.Quantity, line.UnitPrice);
        }

        var subtotal = order.Items.Aggregate(Money.Zero(currency), (acc, i) => acc.Add(i.LineTotal));
        order.TotalAmount = discountAmount is null ? subtotal : subtotal.Subtract(discountAmount);
        if (order.TotalAmount.Amount < 0)
            throw new DomainException("order.discount_invalid", "Discount cannot exceed order subtotal.");

        order.RaiseDomainEvent(new OrderPlacedDomainEvent(order.Id, customerId, order.TotalAmount.Amount, order.TotalAmount.Currency));
        return order;
    }

    public void MarkPaid()
    {
        EnsureTransition(OrderStatus.PendingPayment, OrderStatus.Paid);
        Status = OrderStatus.Paid;
        PaidAtUtc = DateTime.UtcNow;
        RaiseDomainEvent(new OrderPaidDomainEvent(Id));
    }

    public void Confirm()
    {
        if (Status == OrderStatus.Confirmed)
            return;

        if (Status is not (OrderStatus.Paid or OrderStatus.PendingPayment))
            throw new DomainException("order.invalid_transition", $"Cannot confirm order from status {Status}.");

        if (Status == OrderStatus.PendingPayment)
            MarkPaid();

        Status = OrderStatus.Confirmed;
        ConfirmedAtUtc = DateTime.UtcNow;
        RaiseDomainEvent(new OrderConfirmedDomainEvent(Id));
    }

    public void Cancel(string reason)
    {
        if (Status is OrderStatus.Cancelled or OrderStatus.Completed)
            throw new DomainException("order.invalid_transition", $"Cannot cancel order from status {Status}.");

        Status = OrderStatus.Cancelled;
        CancelledAtUtc = DateTime.UtcNow;
        CancellationReason = string.IsNullOrWhiteSpace(reason) ? "Cancelled" : reason.Trim();
        RaiseDomainEvent(new OrderCancelledDomainEvent(Id, CancellationReason));
    }

    public void Complete()
    {
        EnsureTransition(OrderStatus.Confirmed, OrderStatus.Completed);
        Status = OrderStatus.Completed;
        RaiseDomainEvent(new OrderCompletedDomainEvent(Id));
    }

    private void EnsureTransition(OrderStatus expected, OrderStatus next)
    {
        if (Status != expected)
            throw new DomainException("order.invalid_transition", $"Cannot transition from {Status} to {next}.");
    }
}

public sealed record OrderLineSnapshot(
    Guid ProductId,
    Guid SellerId,
    string ProductName,
    int Quantity,
    Money UnitPrice);
