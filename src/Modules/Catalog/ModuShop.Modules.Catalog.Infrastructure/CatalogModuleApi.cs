
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.Modules.Catalog.Application.Abstractions;
using ModuShop.Modules.Catalog.Domain.Enums;

namespace ModuShop.Modules.Catalog.Infrastructure;

public sealed class CatalogModuleApi : ICatalogModuleApi
{
    private readonly IProductRepository _products;

    public CatalogModuleApi(IProductRepository products) => _products = products;

    public async Task<CatalogProductDto?> GetProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetByIdAsync(productId, cancellationToken);
        return product is null ? null : Map(product);
    }

    public async Task<IReadOnlyList<CatalogProductDto>> GetProductsAsync(
        IEnumerable<Guid> productIds,
        CancellationToken cancellationToken = default)
    {
        var results = new List<CatalogProductDto>();
        foreach (var id in productIds.Distinct())
        {
            var product = await _products.GetByIdAsync(id, cancellationToken);
            if (product is not null)
                results.Add(Map(product));
        }

        return results;
    }

    private static CatalogProductDto Map(ModuShop.Modules.Catalog.Domain.Entities.Product product)
        => new(
            product.Id,
            product.SellerId,
            product.CategoryId,
            product.Name,
            product.Status.ToString(),
            product.Variants.Select(v => new CatalogVariantDto(v.Id, v.Sku, v.Name)).ToList());
}
