
using ModuShop.Modules.Inventory.Domain.Entities;

namespace ModuShop.Modules.Inventory.Application.Abstractions;

public interface IStockItemRepository
{
    Task<StockItem?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<StockItem?> GetByReservationIdAsync(Guid reservationId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StockItem>> ListWithExpiredReservationsAsync(DateTime utcNow, CancellationToken cancellationToken = default);
    Task AddAsync(StockItem stockItem, CancellationToken cancellationToken = default);
}

public interface IInventoryUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
