using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Promotion.Domain.Events;

public sealed record PromotionCreatedDomainEvent(Guid PromotionId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record PromotionDeactivatedDomainEvent(Guid PromotionId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
