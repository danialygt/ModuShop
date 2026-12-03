
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Cart.Domain.Events;

public sealed record CartCreatedDomainEvent(Guid CartId, Guid CustomerId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record CartItemAddedDomainEvent(Guid CartId, Guid ProductId, int Quantity) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record CartRecalculatedDomainEvent(Guid CartId, decimal TotalAmount, string Currency) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record CartExpiredDomainEvent(Guid CartId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record CartClearedDomainEvent(Guid CartId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
