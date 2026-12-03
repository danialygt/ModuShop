using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Document.Domain.Events;

namespace ModuShop.Modules.Document.Domain.Entities;

public sealed class DocumentRoot : AggregateRoot<Guid>
{
    private DocumentRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static DocumentRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("document.name_required", "Name is required.");

        var entity = new DocumentRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new DocumentCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new DocumentDeactivatedDomainEvent(Id));
    }
}
