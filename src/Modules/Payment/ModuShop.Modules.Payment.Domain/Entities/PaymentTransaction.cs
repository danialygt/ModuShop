
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Payment.Domain.Enums;
using ModuShop.Modules.Payment.Domain.Events;

namespace ModuShop.Modules.Payment.Domain.Entities;

public sealed class PaymentTransaction : AggregateRoot<Guid>
{
    private PaymentTransaction()
    {
        Amount = Money.Zero();
    }

    public Guid OrderId { get; private set; }
    public Money Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;
    public string? GatewayReference { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static PaymentTransaction Initiate(Guid orderId, Money amount, string idempotencyKey)
    {
        if (orderId == Guid.Empty)
            throw new DomainException("payment.order_required", "OrderId is required.");
        if (amount.Amount <= 0)
            throw new DomainException("payment.amount_invalid", "Payment amount must be positive.");
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new DomainException("payment.idempotency_required", "IdempotencyKey is required.");

        var payment = new PaymentTransaction
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            Amount = amount,
            Status = PaymentStatus.Initiated,
            IdempotencyKey = idempotencyKey.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        payment.RaiseDomainEvent(new PaymentInitiatedDomainEvent(payment.Id, orderId, amount.Amount, amount.Currency));
        return payment;
    }

    /// <summary>
    /// Applies a gateway callback. Duplicate callbacks for an already-terminal payment are ignored.
    /// </summary>
    public bool ApplyCallback(bool success, string gatewayReference, string? failureReason = null)
    {
        if (Status is PaymentStatus.Succeeded or PaymentStatus.Failed or PaymentStatus.Refunded)
            return false;

        if (Status != PaymentStatus.Initiated)
            throw new DomainException("payment.invalid_transition", $"Cannot apply callback from status {Status}.");

        if (success)
        {
            if (string.IsNullOrWhiteSpace(gatewayReference))
                throw new DomainException("payment.gateway_reference_required", "Gateway reference is required for success.");

            Status = PaymentStatus.Succeeded;
            GatewayReference = gatewayReference.Trim();
            CompletedAtUtc = DateTime.UtcNow;
            RaiseDomainEvent(new PaymentSucceededDomainEvent(Id, OrderId, GatewayReference));
            return true;
        }

        Status = PaymentStatus.Failed;
        FailureReason = string.IsNullOrWhiteSpace(failureReason) ? "Payment failed" : failureReason.Trim();
        GatewayReference = string.IsNullOrWhiteSpace(gatewayReference) ? null : gatewayReference.Trim();
        CompletedAtUtc = DateTime.UtcNow;
        RaiseDomainEvent(new PaymentFailedDomainEvent(Id, OrderId, FailureReason));
        return true;
    }

    public void Refund()
    {
        if (Status != PaymentStatus.Succeeded)
            throw new DomainException("payment.invalid_transition", "Only succeeded payments can be refunded.");

        Status = PaymentStatus.Refunded;
        RaiseDomainEvent(new PaymentRefundedDomainEvent(Id, OrderId));
    }
}
