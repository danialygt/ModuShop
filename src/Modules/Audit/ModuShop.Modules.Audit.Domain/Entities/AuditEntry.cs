using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Audit.Domain.Events;

namespace ModuShop.Modules.Audit.Domain.Entities;

/// <summary>
/// Append-only audit record. Entries are never updated after creation.
/// </summary>
public sealed class AuditEntry : AggregateRoot<Guid>
{
    private AuditEntry()
    {
    }

    public string EventType { get; private set; } = string.Empty;
    public string AggregateType { get; private set; } = string.Empty;
    public Guid AggregateId { get; private set; }
    public Guid? ActorUserId { get; private set; }
    public string PayloadJson { get; private set; } = "{}";
    public DateTime OccurredAtUtc { get; private set; }

    public static AuditEntry Record(
        string eventType,
        string aggregateType,
        Guid aggregateId,
        string payloadJson,
        Guid? actorUserId = null)
    {
        if (string.IsNullOrWhiteSpace(eventType))
            throw new DomainException("audit.event_type_required", "Event type is required.");
        if (string.IsNullOrWhiteSpace(aggregateType))
            throw new DomainException("audit.aggregate_type_required", "Aggregate type is required.");
        if (aggregateId == Guid.Empty)
            throw new DomainException("audit.aggregate_id_required", "Aggregate id is required.");

        var entry = new AuditEntry
        {
            Id = Guid.NewGuid(),
            EventType = eventType.Trim(),
            AggregateType = aggregateType.Trim(),
            AggregateId = aggregateId,
            ActorUserId = actorUserId,
            PayloadJson = string.IsNullOrWhiteSpace(payloadJson) ? "{}" : payloadJson,
            OccurredAtUtc = DateTime.UtcNow
        };
        entry.RaiseDomainEvent(new AuditEntryRecordedDomainEvent(entry.Id, entry.EventType, entry.AggregateId));
        return entry;
    }
}
