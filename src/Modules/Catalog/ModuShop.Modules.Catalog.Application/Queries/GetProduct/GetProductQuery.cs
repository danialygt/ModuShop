
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Catalog.Application.Abstractions;

namespace ModuShop.Modules.Catalog.Application.Queries.GetProduct;

public sealed record GetProductQuery(Guid ProductId) : IQuery<ProductDto>;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string? Description,
    Guid SellerId,
    Guid? CategoryId,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? PublishedAtUtc,
    IReadOnlyList<ProductVariantDto> Variants,
    IReadOnlyList<ProductImageDto> Images);

public sealed record ProductVariantDto(Guid Id, string Sku, string Name, bool IsActive);
public sealed record ProductImageDto(Guid Id, string Url, string? AltText, int SortOrder, bool IsPrimary);

public sealed class GetProductQueryHandler : IQueryHandler<GetProductQuery, ProductDto>
{
    private readonly ICatalogReadStore _readStore;

    public GetProductQueryHandler(ICatalogReadStore readStore) => _readStore = readStore;

    public async Task<Result<ProductDto>> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetProductByIdAsync(request.ProductId, cancellationToken);
        if (dto is null)
            return Result.Failure<ProductDto>("catalog.product_not_found", "Product not found.");
        return Result.Success(dto);
    }
}
