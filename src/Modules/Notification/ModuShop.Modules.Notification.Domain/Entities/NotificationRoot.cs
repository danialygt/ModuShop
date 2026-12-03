using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Notification.Domain.Events;

namespace ModuShop.Modules.Notification.Domain.Entities;

public sealed class NotificationRoot : AggregateRoot<Guid>
{
    private NotificationRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static NotificationRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("notification.name_required", "Name is required.");

        var entity = new NotificationRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new NotificationCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new NotificationDeactivatedDomainEvent(Id));
    }
}
