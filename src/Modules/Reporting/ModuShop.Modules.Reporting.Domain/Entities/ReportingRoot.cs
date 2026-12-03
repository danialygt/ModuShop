using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Reporting.Domain.Events;

namespace ModuShop.Modules.Reporting.Domain.Entities;

public sealed class ReportingRoot : AggregateRoot<Guid>
{
    private ReportingRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static ReportingRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("reporting.name_required", "Name is required.");

        var entity = new ReportingRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new ReportingCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new ReportingDeactivatedDomainEvent(Id));
    }
}
