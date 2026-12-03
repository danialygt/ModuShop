using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Promotion.Domain.Events;

namespace ModuShop.Modules.Promotion.Domain.Entities;

public sealed class PromotionRoot : AggregateRoot<Guid>
{
    private PromotionRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static PromotionRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("promotion.name_required", "Name is required.");

        var entity = new PromotionRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new PromotionCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new PromotionDeactivatedDomainEvent(Id));
    }
}
