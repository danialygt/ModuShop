using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Inventory.Application.Abstractions;
using ModuShop.Modules.Inventory.Domain.Entities;

namespace ModuShop.Modules.Inventory.Infrastructure.Persistence;

public sealed class StockItemRepository : IStockItemRepository
{
    private readonly InventoryDbContext _db;

    public StockItemRepository(InventoryDbContext db) => _db = db;

    public Task<StockItem?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
        => _db.StockItems.Include(x => x.Reservations).FirstOrDefaultAsync(x => x.ProductId == productId, cancellationToken);

    public Task<StockItem?> GetByReservationIdAsync(Guid reservationId, CancellationToken cancellationToken = default)
        => _db.StockItems.Include(x => x.Reservations)
            .FirstOrDefaultAsync(x => x.Reservations.Any(r => r.Id == reservationId), cancellationToken);

    public async Task<IReadOnlyList<StockItem>> ListWithExpiredReservationsAsync(
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        return await _db.StockItems
            .Include(x => x.Reservations)
            .Where(x => x.Reservations.Any(r =>
                r.Status == ReservationStatus.Active &&
                r.ExpiresAtUtc != null &&
                r.ExpiresAtUtc <= utcNow))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(StockItem stockItem, CancellationToken cancellationToken = default)
        => await _db.StockItems.AddAsync(stockItem, cancellationToken);
}

public sealed class InventoryUnitOfWork : IInventoryUnitOfWork
{
    private readonly InventoryDbContext _db;

    public InventoryUnitOfWork(InventoryDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}
