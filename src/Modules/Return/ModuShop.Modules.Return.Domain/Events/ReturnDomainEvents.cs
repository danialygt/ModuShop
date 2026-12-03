using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Return.Domain.Events;

public sealed record ReturnCreatedDomainEvent(Guid ReturnId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ReturnDeactivatedDomainEvent(Guid ReturnId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ReturnRequestedDomainEvent(Guid ReturnId, Guid OrderId, Guid CustomerId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ReturnApprovedDomainEvent(
    Guid ReturnId,
    Guid OrderId,
    Guid CustomerId,
    decimal RefundAmount,
    string Currency) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ReturnRejectedDomainEvent(Guid ReturnId, string Reason) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ReturnInspectedDomainEvent(Guid ReturnId, bool Accepted) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ReturnRefundInitiatedDomainEvent(
    Guid ReturnId,
    Guid RefundPaymentId,
    decimal Amount,
    string Currency) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
