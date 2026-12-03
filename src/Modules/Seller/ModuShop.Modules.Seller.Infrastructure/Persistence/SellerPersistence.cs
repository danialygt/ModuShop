using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Seller.Application.Abstractions;
using ModuShop.Modules.Seller.Application.Queries.GetSeller;
using ModuShop.Modules.Seller.Domain.Entities;

namespace ModuShop.Modules.Seller.Infrastructure.Persistence;

public sealed class SellerRepository : ISellerRepository
{
    private readonly SellerDbContext _db;

    public SellerRepository(SellerDbContext db) => _db = db;

    public Task<SellerStore?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Sellers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<SellerStore?> GetByOwnerUserIdAsync(Guid ownerUserId, CancellationToken cancellationToken = default)
        => _db.Sellers.FirstOrDefaultAsync(x => x.OwnerUserId == ownerUserId, cancellationToken);

    public async Task AddAsync(SellerStore aggregate, CancellationToken cancellationToken = default)
        => await _db.Sellers.AddAsync(aggregate, cancellationToken);
}

public sealed class SellerUnitOfWork : ISellerUnitOfWork
{
    private readonly SellerDbContext _db;

    public SellerUnitOfWork(SellerDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class SellerReadStore : ISellerReadStore
{
    private readonly SellerDbContext _db;

    public SellerReadStore(SellerDbContext db) => _db = db;

    public async Task<SellerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Sellers.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new SellerDto(x.Id, x.OwnerUserId, x.StoreName, x.Slug, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
