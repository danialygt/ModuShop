using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Identity.Domain.Events;

namespace ModuShop.Modules.Identity.Domain.Entities;

public sealed class IdentityRoot : AggregateRoot<Guid>
{
    private IdentityRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static IdentityRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("identity.name_required", "Name is required.");

        var entity = new IdentityRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new IdentityCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new IdentityDeactivatedDomainEvent(Id));
    }
}
