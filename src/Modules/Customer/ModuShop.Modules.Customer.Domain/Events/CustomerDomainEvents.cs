using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Customer.Domain.Events;

public sealed record CustomerCreatedDomainEvent(Guid CustomerId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record CustomerDeactivatedDomainEvent(Guid CustomerId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
