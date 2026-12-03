using ModuShop.Modules.Order.Application.Queries.GetOrder;
using ModuShop.Modules.Order.Domain.Entities;

namespace ModuShop.Modules.Order.Application.Abstractions;

public interface IOrderRepository
{
    Task<OrderRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(OrderRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IOrderUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IOrderReadStore
{
    Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
