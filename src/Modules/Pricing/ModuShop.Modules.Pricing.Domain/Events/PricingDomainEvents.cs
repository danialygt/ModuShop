using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Pricing.Domain.Events;

public sealed record PricingCreatedDomainEvent(Guid PricingId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record PricingDeactivatedDomainEvent(Guid PricingId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
