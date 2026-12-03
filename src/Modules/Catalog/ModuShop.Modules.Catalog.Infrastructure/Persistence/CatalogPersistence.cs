using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Catalog.Application.Abstractions;
using ModuShop.Modules.Catalog.Application.Queries.GetCatalog;
using ModuShop.Modules.Catalog.Domain.Entities;
using ModuShop.Modules.Catalog.Infrastructure.Persistence;

namespace ModuShop.Modules.Catalog.Infrastructure.Persistence;

public sealed class CatalogRepository : ICatalogRepository
{
    private readonly CatalogDbContext _db;

    public CatalogRepository(CatalogDbContext db) => _db = db;

    public Task<CatalogRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(CatalogRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class CatalogUnitOfWork : ICatalogUnitOfWork
{
    private readonly CatalogDbContext _db;

    public CatalogUnitOfWork(CatalogDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class CatalogReadStore : ICatalogReadStore
{
    private readonly CatalogDbContext _db;

    public CatalogReadStore(CatalogDbContext db) => _db = db;

    public async Task<CatalogDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new CatalogDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
