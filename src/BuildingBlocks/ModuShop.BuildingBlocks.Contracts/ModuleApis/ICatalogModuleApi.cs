using ModuShop.BuildingBlocks.Contracts.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface ICatalogModuleApi : IModuleApi
{
    Task<CatalogProductDto?> GetProductAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CatalogProductDto>> GetProductsAsync(IEnumerable<Guid> productIds, CancellationToken cancellationToken = default);
}

public sealed record CatalogProductDto(
    Guid ProductId,
    Guid SellerId,
    Guid? CategoryId,
    string Name,
    string Status,
    IReadOnlyList<CatalogVariantDto> Variants);

public sealed record CatalogVariantDto(Guid VariantId, string Sku, string Name);
