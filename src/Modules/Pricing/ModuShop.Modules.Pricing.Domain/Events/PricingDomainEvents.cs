
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Pricing.Domain.Events;

public sealed record ProductPriceCreatedDomainEvent(Guid ProductPriceId, Guid ProductId, decimal Amount, string Currency) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ProductPriceChangedDomainEvent(Guid ProductPriceId, Guid ProductId, decimal Amount, string Currency, DateTime ValidFromUtc) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
