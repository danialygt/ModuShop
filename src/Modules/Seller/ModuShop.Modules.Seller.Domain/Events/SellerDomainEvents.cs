using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Seller.Domain.Events;

public sealed record SellerRegisteredDomainEvent(Guid SellerId, Guid OwnerUserId, string StoreName) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record SellerApprovedDomainEvent(Guid SellerId, Guid OwnerUserId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record SellerSuspendedDomainEvent(Guid SellerId, string Reason) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
