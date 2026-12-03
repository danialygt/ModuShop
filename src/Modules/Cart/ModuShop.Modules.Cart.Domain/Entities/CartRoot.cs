using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Cart.Domain.Events;

namespace ModuShop.Modules.Cart.Domain.Entities;

public sealed class CartRoot : AggregateRoot<Guid>
{
    private CartRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static CartRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("cart.name_required", "Name is required.");

        var entity = new CartRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new CartCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new CartDeactivatedDomainEvent(Id));
    }
}
