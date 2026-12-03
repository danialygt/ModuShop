using ModuShop.Modules.Notification.Application.Queries.GetNotification;
using ModuShop.Modules.Notification.Domain.Entities;

namespace ModuShop.Modules.Notification.Application.Abstractions;

public interface INotificationRepository
{
    Task<NotificationRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(NotificationRoot aggregate, CancellationToken cancellationToken = default);
}

public interface INotificationUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface INotificationReadStore
{
    Task<NotificationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
