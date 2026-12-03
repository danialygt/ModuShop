using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Audit.Domain.Events;

public sealed record AuditCreatedDomainEvent(Guid AuditId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record AuditDeactivatedDomainEvent(Guid AuditId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
