using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Review.Domain.Events;

namespace ModuShop.Modules.Review.Domain.Entities;

public sealed class ReviewRoot : AggregateRoot<Guid>
{
    private ReviewRoot()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Draft";
    public DateTime CreatedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static ReviewRoot Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("review.name_required", "Name is required.");

        var entity = new ReviewRoot
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        entity.RaiseDomainEvent(new ReviewCreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }

    public void Deactivate()
    {
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new ReviewDeactivatedDomainEvent(Id));
    }
}
