using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Notification.Application.Abstractions;
using ModuShop.Modules.Notification.Application.Queries.GetNotification;
using ModuShop.Modules.Notification.Domain.Entities;
using ModuShop.Modules.Notification.Infrastructure.Persistence;

namespace ModuShop.Modules.Notification.Infrastructure.Persistence;

public sealed class NotificationRepository : INotificationRepository
{
    private readonly NotificationDbContext _db;

    public NotificationRepository(NotificationDbContext db) => _db = db;

    public Task<NotificationRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(NotificationRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class NotificationUnitOfWork : INotificationUnitOfWork
{
    private readonly NotificationDbContext _db;

    public NotificationUnitOfWork(NotificationDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class NotificationReadStore : INotificationReadStore
{
    private readonly NotificationDbContext _db;

    public NotificationReadStore(NotificationDbContext db) => _db = db;

    public async Task<NotificationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new NotificationDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
