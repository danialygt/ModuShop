using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Inventory.Application.Abstractions;
using ModuShop.Modules.Inventory.Application.Queries.GetInventory;
using ModuShop.Modules.Inventory.Domain.Entities;
using ModuShop.Modules.Inventory.Infrastructure.Persistence;

namespace ModuShop.Modules.Inventory.Infrastructure.Persistence;

public sealed class InventoryRepository : IInventoryRepository
{
    private readonly InventoryDbContext _db;

    public InventoryRepository(InventoryDbContext db) => _db = db;

    public Task<InventoryRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(InventoryRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class InventoryUnitOfWork : IInventoryUnitOfWork
{
    private readonly InventoryDbContext _db;

    public InventoryUnitOfWork(InventoryDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class InventoryReadStore : IInventoryReadStore
{
    private readonly InventoryDbContext _db;

    public InventoryReadStore(InventoryDbContext db) => _db = db;

    public async Task<InventoryDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new InventoryDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
