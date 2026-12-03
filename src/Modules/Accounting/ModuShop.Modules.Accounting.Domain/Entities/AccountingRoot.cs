using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Accounting.Domain.Events;

namespace ModuShop.Modules.Accounting.Domain.Entities;

public sealed class AccountingRoot : AggregateRoot<Guid>
{
    private AccountingRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static AccountingRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("accounting.name_required", "Name is required.");

        var entity = new AccountingRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new AccountingCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new AccountingDeactivatedDomainEvent(Id));
    }
}
