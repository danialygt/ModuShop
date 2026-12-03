
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Order.Application.Abstractions;

namespace ModuShop.Modules.Order.Application.Queries.GetOrder;

public sealed record GetOrderQuery(Guid OrderId) : IQuery<OrderDetailsDto>;

public sealed record OrderDetailsDto(
    Guid Id,
    Guid CustomerId,
    string Status,
    decimal TotalAmount,
    string Currency,
    DateTime PlacedAtUtc,
    IReadOnlyList<OrderItemDetailsDto> Items,
    IReadOnlyList<SellerGroupDto> SellerGroups);

public sealed record OrderItemDetailsDto(
    Guid ProductId,
    Guid SellerId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    string Currency);

public sealed record SellerGroupDto(Guid SellerId, decimal Subtotal, string Currency);

public sealed class GetOrderQueryHandler : IQueryHandler<GetOrderQuery, OrderDetailsDto>
{
    private readonly IOrderReadStore _readStore;

    public GetOrderQueryHandler(IOrderReadStore readStore) => _readStore = readStore;

    public async Task<Result<OrderDetailsDto>> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.OrderId, cancellationToken);
        if (dto is null)
            return Result.Failure<OrderDetailsDto>("order.not_found", "Order not found.");
        return Result.Success(dto);
    }
}
