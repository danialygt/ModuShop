
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.Modules.Order.Application.Abstractions;
using ModuShop.Modules.Order.Application.Queries.GetOrder;
using ModuShop.Modules.Order.Domain.Sagas;
using OrderAggregate = ModuShop.Modules.Order.Domain.Entities.CustomerOrder;

namespace ModuShop.Modules.Order.Infrastructure.Persistence;

public sealed class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _db;

    public OrderRepository(OrderDbContext db) => _db = db;

    public Task<OrderAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Orders
            .Include(x => x.SellerGroups)
            .ThenInclude(g => g.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<OrderAggregate>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
        => await _db.Orders
            .Include(x => x.SellerGroups)
            .ThenInclude(g => g.Items)
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.PlacedAtUtc)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<OrderAggregate>> ListBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default)
        => await _db.Orders
            .Include(x => x.SellerGroups)
            .ThenInclude(g => g.Items)
            .Where(x => x.SellerGroups.Any(g => g.SellerId == sellerId))
            .OrderByDescending(x => x.PlacedAtUtc)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(OrderAggregate order, CancellationToken cancellationToken = default)
        => await _db.Orders.AddAsync(order, cancellationToken);
}

public sealed class OrderUnitOfWork : IOrderUnitOfWork
{
    private readonly OrderDbContext _db;

    public OrderUnitOfWork(OrderDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);

    public Task AddIntegrationEventAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
        => _db.AddIntegrationEventAsync(integrationEvent, cancellationToken);
}

public sealed class OrderReadStore : IOrderReadStore
{
    private readonly OrderDbContext _db;

    public OrderReadStore(OrderDbContext db) => _db = db;

    public async Task<OrderDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _db.Orders.AsNoTracking()
            .Include(x => x.SellerGroups)
            .ThenInclude(g => g.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return order is null ? null : Map(order);
    }

    public async Task<IReadOnlyList<OrderDetailsDto>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var orders = await _db.Orders.AsNoTracking()
            .Include(x => x.SellerGroups)
            .ThenInclude(g => g.Items)
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.PlacedAtUtc)
            .ToListAsync(cancellationToken);
        return orders.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<OrderDetailsDto>> ListBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default)
    {
        var orders = await _db.Orders.AsNoTracking()
            .Include(x => x.SellerGroups)
            .ThenInclude(g => g.Items)
            .Where(x => x.SellerGroups.Any(g => g.SellerId == sellerId))
            .OrderByDescending(x => x.PlacedAtUtc)
            .ToListAsync(cancellationToken);
        return orders.Select(Map).ToList();
    }

    private static OrderDetailsDto Map(OrderAggregate order) => new(
        order.Id,
        order.CustomerId,
        order.Status.ToString(),
        order.TotalAmount.Amount,
        order.TotalAmount.Currency,
        order.PlacedAtUtc,
        order.Items.Select(i => new OrderItemDetailsDto(
            i.ProductId,
            i.SellerId,
            i.ProductName,
            i.Quantity,
            i.UnitPrice.Amount,
            i.UnitPrice.Currency)).ToList(),
        order.SellerGroups.Select(g => new SellerGroupDto(g.SellerId, g.Subtotal.Amount, g.Subtotal.Currency)).ToList());
}

public sealed class CheckoutSagaRepository : ICheckoutSagaRepository
{
    private readonly OrderDbContext _db;

    public CheckoutSagaRepository(OrderDbContext db) => _db = db;

    public Task<CheckoutSaga?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.CheckoutSagas.Include(x => x.Reservations).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<CheckoutSaga?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
        => _db.CheckoutSagas.Include(x => x.Reservations).FirstOrDefaultAsync(x => x.OrderId == orderId, cancellationToken);

    public async Task AddAsync(CheckoutSaga saga, CancellationToken cancellationToken = default)
        => await _db.CheckoutSagas.AddAsync(saga, cancellationToken);
}
