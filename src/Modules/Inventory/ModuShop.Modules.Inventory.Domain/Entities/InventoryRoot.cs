using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Inventory.Domain.Events;

namespace ModuShop.Modules.Inventory.Domain.Entities;

public sealed class InventoryRoot : AggregateRoot<Guid>
{
    private InventoryRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static InventoryRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("inventory.name_required", "Name is required.");

        var entity = new InventoryRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new InventoryCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new InventoryDeactivatedDomainEvent(Id));
    }
}
