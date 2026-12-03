using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Payment.Domain.Events;

namespace ModuShop.Modules.Payment.Domain.Entities;

public sealed class PaymentRoot : AggregateRoot<Guid>
{
    private PaymentRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static PaymentRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("payment.name_required", "Name is required.");

        var entity = new PaymentRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new PaymentCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new PaymentDeactivatedDomainEvent(Id));
    }
}
