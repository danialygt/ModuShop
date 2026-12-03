using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Shipping.Application.Abstractions;
using ModuShop.Modules.Shipping.Application.Queries.GetShipping;
using ModuShop.Modules.Shipping.Domain.Entities;
using ModuShop.Modules.Shipping.Infrastructure.Persistence;

namespace ModuShop.Modules.Shipping.Infrastructure.Persistence;

public sealed class ShippingRepository : IShippingRepository
{
    private readonly ShippingDbContext _db;

    public ShippingRepository(ShippingDbContext db) => _db = db;

    public Task<ShippingRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(ShippingRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class ShippingUnitOfWork : IShippingUnitOfWork
{
    private readonly ShippingDbContext _db;

    public ShippingUnitOfWork(ShippingDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class ShippingReadStore : IShippingReadStore
{
    private readonly ShippingDbContext _db;

    public ShippingReadStore(ShippingDbContext db) => _db = db;

    public async Task<ShippingDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ShippingDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
