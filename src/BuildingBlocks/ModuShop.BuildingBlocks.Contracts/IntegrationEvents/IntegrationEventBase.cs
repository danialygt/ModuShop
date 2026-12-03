namespace ModuShop.BuildingBlocks.Contracts.IntegrationEvents;

public abstract record IntegrationEventBase : IIntegrationEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
    public abstract string EventType { get; }
    public virtual int Version => 1;
}
