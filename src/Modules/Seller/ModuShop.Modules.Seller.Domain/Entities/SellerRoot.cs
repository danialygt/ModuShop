using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Seller.Domain.Events;

namespace ModuShop.Modules.Seller.Domain.Entities;

public sealed class SellerRoot : AggregateRoot<Guid>
{
    private SellerRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static SellerRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("seller.name_required", "Name is required.");

        var entity = new SellerRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new SellerCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new SellerDeactivatedDomainEvent(Id));
    }
}
