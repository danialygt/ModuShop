using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Seller.Application.Abstractions;
using ModuShop.Modules.Seller.Application.Queries.GetSeller;
using ModuShop.Modules.Seller.Domain.Entities;
using ModuShop.Modules.Seller.Infrastructure.Persistence;

namespace ModuShop.Modules.Seller.Infrastructure.Persistence;

public sealed class SellerRepository : ISellerRepository
{
    private readonly SellerDbContext _db;

    public SellerRepository(SellerDbContext db) => _db = db;

    public Task<SellerRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(SellerRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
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
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new SellerDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
