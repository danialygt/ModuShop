using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Review.Domain.Events;

public sealed record ReviewCreatedDomainEvent(Guid ReviewId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ReviewDeactivatedDomainEvent(Guid ReviewId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
