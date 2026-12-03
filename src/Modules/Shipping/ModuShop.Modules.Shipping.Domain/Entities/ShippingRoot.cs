using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Shipping.Domain.Events;

namespace ModuShop.Modules.Shipping.Domain.Entities;

public sealed class ShippingRoot : AggregateRoot<Guid>
{
    private ShippingRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static ShippingRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("shipping.name_required", "Name is required.");

        var entity = new ShippingRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new ShippingCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new ShippingDeactivatedDomainEvent(Id));
    }
}
