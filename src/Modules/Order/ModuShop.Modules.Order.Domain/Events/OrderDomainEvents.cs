using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Order.Domain.Events;

public sealed record OrderCreatedDomainEvent(Guid OrderId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record OrderDeactivatedDomainEvent(Guid OrderId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
