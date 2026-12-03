using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface ISellerModuleApi : IModuleApi
{
    Task<SellerStoreDto?> GetByIdAsync(Guid sellerId, CancellationToken cancellationToken = default);
    Task<SellerStoreDto?> GetByOwnerUserIdAsync(Guid ownerUserId, CancellationToken cancellationToken = default);
    Task<bool> IsOwnedByUserAsync(Guid sellerId, Guid userId, CancellationToken cancellationToken = default);
}

public sealed record SellerStoreDto(
    Guid SellerId,
    Guid OwnerUserId,
    string StoreName,
    string Status);
