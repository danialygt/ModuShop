using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Pricing.Domain.Events;

namespace ModuShop.Modules.Pricing.Domain.Entities;

public sealed class PricingRoot : AggregateRoot<Guid>
{
    private PricingRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static PricingRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("pricing.name_required", "Name is required.");

        var entity = new PricingRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new PricingCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new PricingDeactivatedDomainEvent(Id));
    }
}
