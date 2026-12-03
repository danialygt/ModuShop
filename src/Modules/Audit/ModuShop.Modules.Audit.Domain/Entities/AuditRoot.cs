using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Audit.Domain.Events;

namespace ModuShop.Modules.Audit.Domain.Entities;

public sealed class AuditRoot : AggregateRoot<Guid>
{
    private AuditRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static AuditRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("audit.name_required", "Name is required.");

        var entity = new AuditRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new AuditCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new AuditDeactivatedDomainEvent(Id));
    }
}
