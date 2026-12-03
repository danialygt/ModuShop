using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Order.Application.Abstractions;

namespace ModuShop.Modules.Order.Application.Queries.GetOrder;

public sealed record GetOrderQuery(Guid Id) : IQuery<OrderDto>;

public sealed record OrderDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetOrderQueryHandler : IQueryHandler<GetOrderQuery, OrderDto>
{
    private readonly IOrderReadStore _readStore;

    public GetOrderQueryHandler(IOrderReadStore readStore) => _readStore = readStore;

    public async Task<Result<OrderDto>> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<OrderDto>("order.not_found", "Order not found.");
        return Result.Success(dto);
    }
}
