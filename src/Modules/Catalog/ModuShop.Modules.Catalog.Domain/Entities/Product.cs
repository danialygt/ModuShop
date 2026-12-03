
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Catalog.Domain.Enums;
using ModuShop.Modules.Catalog.Domain.Events;

namespace ModuShop.Modules.Catalog.Domain.Entities;

public sealed class Product : AggregateRoot<Guid>
{
    private readonly List<ProductVariant> _variants = [];
    private readonly List<ProductImage> _images = [];

    private Product()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid SellerId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public ProductStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PublishedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public IReadOnlyCollection<ProductVariant> Variants => _variants.AsReadOnly();
    public IReadOnlyCollection<ProductImage> Images => _images.AsReadOnly();

    public static Product Create(string name, Guid sellerId, Guid? categoryId = null, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("catalog.product_name_required", "Product name is required.");
        if (sellerId == Guid.Empty)
            throw new DomainException("catalog.seller_required", "SellerId is required.");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim(),
            SellerId = sellerId,
            CategoryId = categoryId,
            Status = ProductStatus.Draft,
            CreatedAtUtc = DateTime.UtcNow
        };

        product.RaiseDomainEvent(new ProductCreatedDomainEvent(product.Id, product.SellerId, product.Name));
        return product;
    }

    public void UpdateDetails(string name, string? description, Guid? categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("catalog.product_name_required", "Product name is required.");

        Name = name.Trim();
        Description = description?.Trim();
        CategoryId = categoryId;
    }

    public ProductVariant AddVariant(string sku, string name)
    {
        if (_variants.Any(v => v.Sku.Equals(sku.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new DomainException("catalog.variant_sku_duplicate", "Variant SKU already exists on this product.");

        var variant = ProductVariant.Create(Id, sku, name);
        _variants.Add(variant);
        return variant;
    }

    public ProductImage AddImage(string url, string? altText, int sortOrder, bool isPrimary, string contentType, long sizeBytes)
    {
        if (isPrimary)
        {
            foreach (var image in _images)
                image.SetPrimary(false);
        }

        var productImage = ProductImage.Create(Id, url, altText, sortOrder, isPrimary, contentType, sizeBytes);
        _images.Add(productImage);
        return productImage;
    }

    public void Publish()
    {
        if (Status == ProductStatus.Published)
            return;

        if (string.IsNullOrWhiteSpace(Name))
            throw new DomainException("catalog.cannot_publish_without_name", "Cannot publish a product without a name.");
        if (CategoryId is null || CategoryId == Guid.Empty)
            throw new DomainException("catalog.cannot_publish_without_category", "Cannot publish a product without a category.");

        Status = ProductStatus.Published;
        PublishedAtUtc = DateTime.UtcNow;
        RaiseDomainEvent(new ProductPublishedDomainEvent(Id, SellerId, Name));
    }

    public void Unpublish()
    {
        if (Status != ProductStatus.Published)
            return;

        Status = ProductStatus.Unpublished;
        RaiseDomainEvent(new ProductUnpublishedDomainEvent(Id));
    }
}
