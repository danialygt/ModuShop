using Microsoft.EntityFrameworkCore;

namespace ModuShop.BuildingBlocks.Infrastructure.Persistence.Inbox;

/// <summary>
/// At-most-once consumer claim for integration events (Inbox pattern).
/// Composite uniqueness is (EventId, Consumer).
/// </summary>
public static class InboxGuard
{
    public static async Task<bool> TryAcquireAsync(
        ModuleDbContextBase db,
        Guid eventId,
        string consumer,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(consumer))
            throw new ArgumentException("Consumer name is required.", nameof(consumer));

        var exists = await db.InboxMessages
            .AsNoTracking()
            .AnyAsync(x => x.Id == eventId && x.Consumer == consumer, cancellationToken);

        if (exists)
            return false;

        db.InboxMessages.Add(new InboxMessage
        {
            Id = eventId,
            Consumer = consumer.Trim(),
            ReceivedOnUtc = DateTime.UtcNow
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear();
            return false;
        }
    }

    public static async Task MarkProcessedAsync(
        ModuleDbContextBase db,
        Guid eventId,
        string consumer,
        CancellationToken cancellationToken = default)
    {
        var row = await db.InboxMessages
            .FirstOrDefaultAsync(x => x.Id == eventId && x.Consumer == consumer, cancellationToken);

        if (row is null)
            return;

        row.ProcessedOnUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
    }
}
