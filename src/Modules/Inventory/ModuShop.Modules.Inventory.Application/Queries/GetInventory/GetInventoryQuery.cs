using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Inventory.Application.Abstractions;

namespace ModuShop.Modules.Inventory.Application.Queries.GetInventory;

public sealed record GetInventoryQuery(Guid Id) : IQuery<InventoryDto>;

public sealed record InventoryDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetInventoryQueryHandler : IQueryHandler<GetInventoryQuery, InventoryDto>
{
    private readonly IInventoryReadStore _readStore;

    public GetInventoryQueryHandler(IInventoryReadStore readStore) => _readStore = readStore;

    public async Task<Result<InventoryDto>> Handle(GetInventoryQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<InventoryDto>("inventory.not_found", "Inventory not found.");
        return Result.Success(dto);
    }
}
