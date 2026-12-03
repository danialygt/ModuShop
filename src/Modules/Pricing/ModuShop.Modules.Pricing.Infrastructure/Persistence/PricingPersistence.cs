using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Pricing.Application.Abstractions;
using ModuShop.Modules.Pricing.Application.Queries.GetPricing;
using ModuShop.Modules.Pricing.Domain.Entities;
using ModuShop.Modules.Pricing.Infrastructure.Persistence;

namespace ModuShop.Modules.Pricing.Infrastructure.Persistence;

public sealed class PricingRepository : IPricingRepository
{
    private readonly PricingDbContext _db;

    public PricingRepository(PricingDbContext db) => _db = db;

    public Task<PricingRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(PricingRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class PricingUnitOfWork : IPricingUnitOfWork
{
    private readonly PricingDbContext _db;

    public PricingUnitOfWork(PricingDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class PricingReadStore : IPricingReadStore
{
    private readonly PricingDbContext _db;

    public PricingReadStore(PricingDbContext db) => _db = db;

    public async Task<PricingDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new PricingDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
