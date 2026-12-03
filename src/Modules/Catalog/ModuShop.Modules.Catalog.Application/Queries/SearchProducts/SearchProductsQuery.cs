using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Catalog.Application.Abstractions;
using ModuShop.Modules.Catalog.Application.Queries.GetProduct;

namespace ModuShop.Modules.Catalog.Application.Queries.SearchProducts;

public sealed record SearchProductsQuery(string? Search) : IQuery<IReadOnlyList<ProductDto>>;

public sealed class SearchProductsQueryHandler : IQueryHandler<SearchProductsQuery, IReadOnlyList<ProductDto>>
{
    private readonly ICatalogReadStore _readStore;

    public SearchProductsQueryHandler(ICatalogReadStore readStore) => _readStore = readStore;

    public async Task<Result<IReadOnlyList<ProductDto>>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
    {
        var items = await _readStore.SearchProductsAsync(request.Search, cancellationToken);
        return Result.Success(items);
    }
}
