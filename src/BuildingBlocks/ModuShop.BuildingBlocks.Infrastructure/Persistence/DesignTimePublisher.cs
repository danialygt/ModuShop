using MediatR;

namespace ModuShop.BuildingBlocks.Infrastructure.Persistence;

/// <summary>
/// No-op MediatR publisher for EF design-time factories (migrations).
/// </summary>
public sealed class DesignTimePublisher : IPublisher
{
    public Task Publish(object notification, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification
        => Task.CompletedTask;
}
