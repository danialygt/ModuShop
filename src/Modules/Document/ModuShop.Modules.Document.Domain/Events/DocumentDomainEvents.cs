using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Document.Domain.Events;

public sealed record DocumentRegisteredDomainEvent(Guid DocumentId, string StorageKey, string Kind) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record DocumentDeletedDomainEvent(Guid DocumentId, string StorageKey) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
