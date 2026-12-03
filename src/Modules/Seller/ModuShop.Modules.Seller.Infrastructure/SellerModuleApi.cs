using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.Modules.Seller.Infrastructure.Persistence;

namespace ModuShop.Modules.Seller.Infrastructure;

public sealed class SellerModuleApi : ISellerModuleApi
{
    private readonly SellerDbContext _db;

    public SellerModuleApi(SellerDbContext db) => _db = db;

    public async Task<SellerStoreDto?> GetByIdAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        var seller = await _db.Sellers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == sellerId, cancellationToken);
        return seller is null
            ? null
            : new SellerStoreDto(seller.Id, seller.OwnerUserId, seller.StoreName, seller.Status.ToString());
    }

    public async Task<SellerStoreDto?> GetByOwnerUserIdAsync(Guid ownerUserId, CancellationToken cancellationToken = default)
    {
        var seller = await _db.Sellers.AsNoTracking()
            .FirstOrDefaultAsync(x => x.OwnerUserId == ownerUserId, cancellationToken);
        return seller is null
            ? null
            : new SellerStoreDto(seller.Id, seller.OwnerUserId, seller.StoreName, seller.Status.ToString());
    }

    public async Task<bool> IsOwnedByUserAsync(Guid sellerId, Guid userId, CancellationToken cancellationToken = default)
    {
        var seller = await GetByIdAsync(sellerId, cancellationToken);
        return seller is not null && seller.OwnerUserId == userId;
    }
}
