using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Document.Domain.Events;

public sealed record DocumentCreatedDomainEvent(Guid DocumentId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record DocumentDeactivatedDomainEvent(Guid DocumentId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
