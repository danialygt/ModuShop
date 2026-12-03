using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Inventory.Domain.Events;

public sealed record StockReservedDomainEvent(
    Guid ReservationId,
    Guid ProductId,
    int Quantity,
    Guid? OrderId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record StockReleasedDomainEvent(
    Guid ReservationId,
    Guid ProductId,
    int Quantity) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record StockCommittedDomainEvent(
    Guid ReservationId,
    Guid ProductId,
    int Quantity) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
