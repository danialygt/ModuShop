
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Catalog.Domain.Events;

public sealed record ProductCreatedDomainEvent(Guid ProductId, Guid SellerId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ProductPublishedDomainEvent(Guid ProductId, Guid SellerId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ProductUnpublishedDomainEvent(Guid ProductId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record CategoryCreatedDomainEvent(Guid CategoryId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
