using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Seller.Domain.Events;

public sealed record SellerCreatedDomainEvent(Guid SellerId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record SellerDeactivatedDomainEvent(Guid SellerId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
