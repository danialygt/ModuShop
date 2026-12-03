
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Catalog.Domain.Events;

namespace ModuShop.Modules.Catalog.Domain.Entities;

public sealed class Category : AggregateRoot<Guid>
{
    private Category()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid? ParentCategoryId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static Category Create(string name, string? description = null, Guid? parentCategoryId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("catalog.category_name_required", "Category name is required.");

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim(),
            ParentCategoryId = parentCategoryId,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        category.RaiseDomainEvent(new CategoryCreatedDomainEvent(category.Id, category.Name));
        return category;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("catalog.category_name_required", "Category name is required.");
        Name = name.Trim();
    }

    public void Deactivate() => IsActive = false;
}
