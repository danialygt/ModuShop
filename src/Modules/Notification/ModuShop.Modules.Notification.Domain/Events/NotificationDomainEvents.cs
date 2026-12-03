using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Notification.Domain.Events;

public sealed record NotificationCreatedDomainEvent(Guid NotificationId, string Name) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public sealed record NotificationDeactivatedDomainEvent(Guid NotificationId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
