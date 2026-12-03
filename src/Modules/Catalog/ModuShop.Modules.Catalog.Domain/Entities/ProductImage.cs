
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.Catalog.Domain.Entities;

public sealed class ProductImage : Entity<Guid>
{
    private ProductImage()
    {
    }

    public Guid ProductId { get; private set; }
    public string Url { get; private set; } = string.Empty;
    public string? AltText { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsPrimary { get; private set; }
    public string ContentType { get; private set; } = "image/jpeg";
    public long SizeBytes { get; private set; }

    internal static ProductImage Create(
        Guid productId,
        string url,
        string? altText,
        int sortOrder,
        bool isPrimary,
        string contentType,
        long sizeBytes)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new DomainException("catalog.image_url_required", "Image URL is required.");
        if (sizeBytes < 0)
            throw new DomainException("catalog.image_size_invalid", "Image size cannot be negative.");

        return new ProductImage
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Url = url.Trim(),
            AltText = altText?.Trim(),
            SortOrder = sortOrder,
            IsPrimary = isPrimary,
            ContentType = string.IsNullOrWhiteSpace(contentType) ? "image/jpeg" : contentType.Trim(),
            SizeBytes = sizeBytes
        };
    }

    internal void SetPrimary(bool isPrimary) => IsPrimary = isPrimary;
}
