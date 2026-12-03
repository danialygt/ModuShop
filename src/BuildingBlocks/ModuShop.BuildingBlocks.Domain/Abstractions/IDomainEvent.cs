namespace ModuShop.BuildingBlocks.Domain.Abstractions;

/// <summary>
/// Domain Event: something meaningful that happened inside a bounded context / aggregate.
/// Raised in-memory and dispatched after the local transaction succeeds (or collected into Outbox as Integration Events).
/// </summary>
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OccurredOnUtc { get; }
}
