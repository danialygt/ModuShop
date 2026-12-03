using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface ICartModuleApi : IModuleApi
{
    Task<CartSnapshotDto?> GetCartSnapshotAsync(Guid cartId, CancellationToken cancellationToken = default);
    Task<Result> ClearCartAsync(Guid cartId, CancellationToken cancellationToken = default);
}

public sealed record CartSnapshotDto(
    Guid CartId,
    Guid CustomerId,
    DateTime ExpiresAtUtc,
    IReadOnlyList<CartSnapshotItemDto> Items,
    decimal TotalAmount,
    string Currency);

public sealed record CartSnapshotItemDto(
    Guid ProductId,
    Guid SellerId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    string Currency);
