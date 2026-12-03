
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Catalog.Domain.Entities;

public sealed class ProductVariant : Entity<Guid>
{
    private ProductVariant()
    {
    }

    public Guid ProductId { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    internal static ProductVariant Create(Guid productId, string sku, string name)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new DomainException("catalog.variant_sku_required", "Variant SKU is required.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("catalog.variant_name_required", "Variant name is required.");

        return new ProductVariant
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Sku = sku.Trim(),
            Name = name.Trim(),
            IsActive = true
        };
    }

    internal void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("catalog.variant_name_required", "Variant name is required.");
        Name = name.Trim();
    }

    internal void Deactivate() => IsActive = false;
}
