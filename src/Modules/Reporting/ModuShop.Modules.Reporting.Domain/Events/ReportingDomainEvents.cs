using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Reporting.Domain.Events;

public sealed record ReportingCreatedDomainEvent(Guid ReportingId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record ReportingDeactivatedDomainEvent(Guid ReportingId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
