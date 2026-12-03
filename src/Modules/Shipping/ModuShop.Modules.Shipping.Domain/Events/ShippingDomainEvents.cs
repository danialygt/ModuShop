using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Shipping.Domain.Events;

public sealed record ShipmentCreatedDomainEvent(Guid ShipmentId, Guid OrderId, Guid SellerId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ShipmentDeliveredDomainEvent(Guid ShipmentId, Guid OrderId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
