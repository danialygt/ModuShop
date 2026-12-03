using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Return.Domain.Events;

public sealed record ReturnCreatedDomainEvent(Guid ReturnId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ReturnDeactivatedDomainEvent(Guid ReturnId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
