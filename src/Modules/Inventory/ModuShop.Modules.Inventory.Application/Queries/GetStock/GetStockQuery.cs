
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Inventory.Application.Abstractions;

namespace ModuShop.Modules.Inventory.Application.Queries.GetStock;

public sealed record GetStockQuery(Guid ProductId) : IQuery<StockDto>;

public sealed record StockDto(Guid Id, Guid ProductId, int QuantityOnHand, int QuantityReserved, int QuantityAvailable);

public sealed class GetStockQueryHandler : IQueryHandler<GetStockQuery, StockDto>
{
    private readonly IStockItemRepository _repository;

    public GetStockQueryHandler(IStockItemRepository repository) => _repository = repository;

    public async Task<Result<StockDto>> Handle(GetStockQuery request, CancellationToken cancellationToken)
    {
        var stock = await _repository.GetByProductIdAsync(request.ProductId, cancellationToken);
        if (stock is null)
            return Result.Failure<StockDto>("inventory.stock_not_found", "Stock item not found.");

        return Result.Success(new StockDto(
            stock.Id,
            stock.ProductId,
            stock.QuantityOnHand,
            stock.QuantityReserved,
            stock.QuantityAvailable));
    }
}
