using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Review.Domain.Events;

public sealed record ReviewSubmittedDomainEvent(Guid ReviewId, Guid ProductId, int Rating) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ReviewApprovedDomainEvent(Guid ReviewId, Guid ProductId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ReviewRejectedDomainEvent(Guid ReviewId, string Reason) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
