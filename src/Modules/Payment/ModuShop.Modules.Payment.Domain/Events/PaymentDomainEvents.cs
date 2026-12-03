using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Payment.Domain.Events;

public sealed record PaymentCreatedDomainEvent(Guid PaymentId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record PaymentDeactivatedDomainEvent(Guid PaymentId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
