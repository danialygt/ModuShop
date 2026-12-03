using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Shipping.Domain.Events;

public sealed record ShippingCreatedDomainEvent(Guid ShippingId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ShippingDeactivatedDomainEvent(Guid ShippingId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
