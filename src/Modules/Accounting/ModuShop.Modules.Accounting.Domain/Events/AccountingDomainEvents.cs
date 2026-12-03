using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Accounting.Domain.Events;

public sealed record AccountingCreatedDomainEvent(Guid AccountingId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record AccountingDeactivatedDomainEvent(Guid AccountingId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
