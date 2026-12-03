using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Customer.Domain.Events;

namespace ModuShop.Modules.Customer.Domain.Entities;

public sealed class CustomerRoot : AggregateRoot<Guid>
{
    private CustomerRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static CustomerRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("customer.name_required", "Name is required.");

        var entity = new CustomerRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new CustomerCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new CustomerDeactivatedDomainEvent(Id));
    }
}
