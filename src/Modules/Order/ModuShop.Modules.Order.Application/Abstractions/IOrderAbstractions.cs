using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.Modules.Order.Application.Queries.GetOrder;
using ModuShop.Modules.Order.Domain.Entities;
using ModuShop.Modules.Order.Domain.Sagas;

namespace ModuShop.Modules.Order.Application.Abstractions;

public interface IOrderRepository
{
    Task<CustomerOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CustomerOrder>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CustomerOrder>> ListBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default);
    Task AddAsync(CustomerOrder order, CancellationToken cancellationToken = default);
}

public interface ICheckoutSagaRepository
{
    Task<CheckoutSaga?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CheckoutSaga?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task AddAsync(CheckoutSaga saga, CancellationToken cancellationToken = default);
}

public interface IOrderUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task AddIntegrationEventAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}

public interface IOrderReadStore
{
    Task<OrderDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderDetailsDto>> ListByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderDetailsDto>> ListBySellerAsync(Guid sellerId, CancellationToken cancellationToken = default);
}
