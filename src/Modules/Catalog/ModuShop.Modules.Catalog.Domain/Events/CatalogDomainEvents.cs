using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Catalog.Domain.Events;

public sealed record CatalogCreatedDomainEvent(Guid CatalogId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record CatalogDeactivatedDomainEvent(Guid CatalogId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
