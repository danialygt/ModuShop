using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Audit.Domain.Events;

public sealed record AuditEntryRecordedDomainEvent(Guid EntryId, string EventType, Guid AggregateId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
