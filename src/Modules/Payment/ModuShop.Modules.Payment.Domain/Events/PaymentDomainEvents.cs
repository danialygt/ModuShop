using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Payment.Domain.Events;

public sealed record PaymentInitiatedDomainEvent(Guid PaymentId, Guid OrderId, decimal Amount, string Currency) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record PaymentSucceededDomainEvent(Guid PaymentId, Guid OrderId, string GatewayReference) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record PaymentFailedDomainEvent(Guid PaymentId, Guid OrderId, string Reason) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record PaymentRefundedDomainEvent(Guid PaymentId, Guid OrderId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
