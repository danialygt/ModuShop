using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Notification.Domain.Entities;
using ModuShop.Modules.Notification.Infrastructure.Persistence;

namespace ModuShop.Modules.Notification.Infrastructure;

public sealed class NotificationModuleApi : INotificationModuleApi
{
    private readonly NotificationDbContext _db;

    public NotificationModuleApi(NotificationDbContext db) => _db = db;

    public async Task<Result<Guid>> EnqueueAsync(
        Guid userId,
        string channel,
        string templateKey,
        string payloadJson,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.TryParse<NotificationChannel>(channel, ignoreCase: true, out var parsed))
            return Result.Failure<Guid>("notification.channel_invalid", $"Unknown channel '{channel}'.");

        try
        {
            var message = NotificationMessage.Enqueue(userId, parsed, templateKey, payloadJson);
            // Simulated immediate send for educational demo.
            message.MarkSent();
            await _db.Messages.AddAsync(message, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success(message.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
