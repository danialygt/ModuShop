using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Cart.Domain.Events;

public sealed record CartCreatedDomainEvent(Guid CartId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record CartDeactivatedDomainEvent(Guid CartId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
