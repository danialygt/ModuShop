using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Notification.Domain.Entities;

public enum NotificationChannel
{
    Email = 1,
    Sms = 2,
    InApp = 3
}

public enum NotificationStatus
{
    Pending = 0,
    Sent = 1,
    Failed = 2
}

/// <summary>
/// Simulated notification with retry-friendly status tracking.
/// </summary>
public sealed class NotificationMessage : AggregateRoot<Guid>
{
    private NotificationMessage()
    {
    }

    public Guid UserId { get; private set; }
    public NotificationChannel Channel { get; private set; }
    public string TemplateKey { get; private set; } = string.Empty;
    public string PayloadJson { get; private set; } = "{}";
    public NotificationStatus Status { get; private set; }
    public int AttemptCount { get; private set; }
    public string? LastError { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? SentAtUtc { get; private set; }

    public static NotificationMessage Enqueue(
        Guid userId,
        NotificationChannel channel,
        string templateKey,
        string payloadJson)
    {
        if (userId == Guid.Empty)
            throw new DomainException("notification.user_required", "UserId is required.");
        if (string.IsNullOrWhiteSpace(templateKey))
            throw new DomainException("notification.template_required", "TemplateKey is required.");

        return new NotificationMessage
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Channel = channel,
            TemplateKey = templateKey.Trim(),
            PayloadJson = string.IsNullOrWhiteSpace(payloadJson) ? "{}" : payloadJson,
            Status = NotificationStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void MarkSent()
    {
        Status = NotificationStatus.Sent;
        SentAtUtc = DateTime.UtcNow;
        LastError = null;
        AttemptCount++;
    }

    public void MarkFailed(string error)
    {
        Status = NotificationStatus.Failed;
        LastError = error;
        AttemptCount++;
    }

    public bool CanRetry(int maxAttempts = 5)
        => Status == NotificationStatus.Failed && AttemptCount < maxAttempts;
}
