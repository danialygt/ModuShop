using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface IOrderModuleApi : IModuleApi
{
    Task<OrderDto?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderDto>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderDto>> ListBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default);
    Task<bool> CustomerPurchasedProductAsync(Guid customerId, Guid productId, CancellationToken cancellationToken = default);
    Task<Result> MarkPaidAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<Result> ConfirmAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<Result> CancelAsync(Guid orderId, string reason, CancellationToken cancellationToken = default);
}

public sealed record OrderDto(
    Guid OrderId,
    Guid CustomerId,
    string Status,
    decimal TotalAmount,
    string Currency,
    IReadOnlyList<OrderItemDto> Items);

public sealed record OrderItemDto(
    Guid ItemId,
    Guid ProductId,
    Guid SellerId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    string Currency);
