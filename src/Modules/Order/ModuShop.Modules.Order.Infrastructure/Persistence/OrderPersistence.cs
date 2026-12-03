using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Order.Application.Abstractions;
using ModuShop.Modules.Order.Application.Queries.GetOrder;
using ModuShop.Modules.Order.Domain.Entities;
using ModuShop.Modules.Order.Infrastructure.Persistence;

namespace ModuShop.Modules.Order.Infrastructure.Persistence;

public sealed class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _db;

    public OrderRepository(OrderDbContext db) => _db = db;

    public Task<OrderRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(OrderRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class OrderUnitOfWork : IOrderUnitOfWork
{
    private readonly OrderDbContext _db;

    public OrderUnitOfWork(OrderDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class OrderReadStore : IOrderReadStore
{
    private readonly OrderDbContext _db;

    public OrderReadStore(OrderDbContext db) => _db = db;

    public async Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new OrderDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
