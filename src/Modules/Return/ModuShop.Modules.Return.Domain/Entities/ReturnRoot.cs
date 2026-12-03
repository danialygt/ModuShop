using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Return.Domain.Events;

namespace ModuShop.Modules.Return.Domain.Entities;

public sealed class ReturnRoot : AggregateRoot<Guid>
{
    private ReturnRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static ReturnRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("return.name_required", "Name is required.");

        var entity = new ReturnRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new ReturnCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new ReturnDeactivatedDomainEvent(Id));
    }
}
