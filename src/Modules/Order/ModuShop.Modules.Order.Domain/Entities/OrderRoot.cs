using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Order.Domain.Events;

namespace ModuShop.Modules.Order.Domain.Entities;

public sealed class OrderRoot : AggregateRoot<Guid>
{
    private OrderRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static OrderRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("order.name_required", "Name is required.");

        var entity = new OrderRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new OrderCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new OrderDeactivatedDomainEvent(Id));
    }
}
