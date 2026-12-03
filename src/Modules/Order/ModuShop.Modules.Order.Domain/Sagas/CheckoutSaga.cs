using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Order.Domain.Sagas;

public enum CheckoutSagaState
{
    Started = 0,
    CartValidated = 1,
    InventoryReserved = 2,
    OrderCreated = 3,
    PaymentInitiated = 4,
    Completed = 5,
    Compensating = 6,
    Compensated = 7,
    Failed = 8
}

/// <summary>
/// Persisted checkout process-manager state (order schema).
/// </summary>
public sealed class CheckoutSaga
{
    private CheckoutSaga()
    {
    }

    public Guid Id { get; private set; }
    public Guid CartId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid? OrderId { get; private set; }
    public Guid? PaymentId { get; private set; }
    public CheckoutSagaState State { get; private set; }
    public string Currency { get; private set; } = "IRR";
    public decimal TotalAmount { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    private readonly List<CheckoutSagaReservation> _reservations = [];
    public IReadOnlyCollection<CheckoutSagaReservation> Reservations => _reservations.AsReadOnly();

    public static CheckoutSaga Start(Guid cartId, Guid customerId)
    {
        if (cartId == Guid.Empty)
            throw new DomainException("checkout.cart_required", "CartId is required.");
        if (customerId == Guid.Empty)
            throw new DomainException("checkout.customer_required", "CustomerId is required.");

        var now = DateTime.UtcNow;
        return new CheckoutSaga
        {
            Id = Guid.NewGuid(),
            CartId = cartId,
            CustomerId = customerId,
            State = CheckoutSagaState.Started,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    public void MarkCartValidated(decimal totalAmount, string currency)
    {
        EnsureState(CheckoutSagaState.Started);
        TotalAmount = totalAmount;
        Currency = currency;
        Transition(CheckoutSagaState.CartValidated);
    }

    public void AddReservation(Guid productId, Guid reservationId, int quantity)
    {
        EnsureState(CheckoutSagaState.CartValidated, CheckoutSagaState.InventoryReserved);
        _reservations.Add(new CheckoutSagaReservation(productId, reservationId, quantity));
        Transition(CheckoutSagaState.InventoryReserved);
    }

    public void MarkOrderCreated(Guid orderId)
    {
        EnsureState(CheckoutSagaState.InventoryReserved);
        OrderId = orderId;
        Transition(CheckoutSagaState.OrderCreated);
    }

    public void MarkPaymentInitiated(Guid paymentId)
    {
        EnsureState(CheckoutSagaState.OrderCreated);
        PaymentId = paymentId;
        Transition(CheckoutSagaState.PaymentInitiated);
    }

    public void MarkCompleted()
    {
        EnsureState(CheckoutSagaState.PaymentInitiated);
        Transition(CheckoutSagaState.Completed);
    }

    public void BeginCompensation(string reason)
    {
        if (State is CheckoutSagaState.Completed or CheckoutSagaState.Compensated)
            return;

        FailureReason = reason;
        Transition(CheckoutSagaState.Compensating);
    }

    public void MarkCompensated()
    {
        EnsureState(CheckoutSagaState.Compensating);
        Transition(CheckoutSagaState.Compensated);
    }

    public void MarkFailed(string reason)
    {
        FailureReason = reason;
        Transition(CheckoutSagaState.Failed);
    }

    private void EnsureState(params CheckoutSagaState[] expected)
    {
        if (!expected.Contains(State))
            throw new DomainException("checkout.invalid_state", $"Unexpected saga state {State}.");
    }

    private void Transition(CheckoutSagaState next)
    {
        State = next;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}

public sealed class CheckoutSagaReservation
{
    private CheckoutSagaReservation()
    {
    }

    public CheckoutSagaReservation(Guid productId, Guid reservationId, int quantity)
    {
        ProductId = productId;
        ReservationId = reservationId;
        Quantity = quantity;
    }

    public Guid ProductId { get; private set; }
    public Guid ReservationId { get; private set; }
    public int Quantity { get; private set; }
}
