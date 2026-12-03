using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Reporting.Domain.Events;

public sealed record DailySalesUpdatedDomainEvent(
    Guid SnapshotId,
    DateOnly DayUtc,
    int PaidOrderCount,
    decimal GrossAmount,
    string Currency) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
