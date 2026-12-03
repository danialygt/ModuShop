using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Identity.Domain.Events;

public sealed record IdentityCreatedDomainEvent(Guid IdentityId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record IdentityDeactivatedDomainEvent(Guid IdentityId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
