using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Catalog.Domain.Events;

namespace ModuShop.Modules.Catalog.Domain.Entities;

public sealed class CatalogRoot : AggregateRoot<Guid>
{
    private CatalogRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static CatalogRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("catalog.name_required", "Name is required.");

        var entity = new CatalogRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new CatalogCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new CatalogDeactivatedDomainEvent(Id));
    }
}
