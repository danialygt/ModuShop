namespace ModuShop.BuildingBlocks.Contracts.IntegrationEvents;

/// <summary>
/// Integration Event: a durable, versioned message published across module boundaries via Outbox.
/// Unlike Domain Events, Integration Events must survive process crashes and be idempotently consumed (Inbox).
/// </summary>
public interface IIntegrationEvent
{
    Guid EventId { get; }
    DateTime OccurredOnUtc { get; }
    string EventType { get; }
    int Version { get; }
}
