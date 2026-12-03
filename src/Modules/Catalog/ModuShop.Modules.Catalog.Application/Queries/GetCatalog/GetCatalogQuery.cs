using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Catalog.Application.Abstractions;

namespace ModuShop.Modules.Catalog.Application.Queries.GetCatalog;

public sealed record GetCatalogQuery(Guid Id) : IQuery<CatalogDto>;

public sealed record CatalogDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetCatalogQueryHandler : IQueryHandler<GetCatalogQuery, CatalogDto>
{
    private readonly ICatalogReadStore _readStore;

    public GetCatalogQueryHandler(ICatalogReadStore readStore) => _readStore = readStore;

    public async Task<Result<CatalogDto>> Handle(GetCatalogQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<CatalogDto>("catalog.not_found", "Catalog not found.");
        return Result.Success(dto);
    }
}
