using ModuShop.Modules.Customer.Application.Queries.GetCustomer;
using ModuShop.Modules.Customer.Domain.Entities;

namespace ModuShop.Modules.Customer.Application.Abstractions;

public interface ICustomerRepository
{
    Task<CustomerRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(CustomerRoot aggregate, CancellationToken cancellationToken = default);
}

public interface ICustomerUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ICustomerReadStore
{
    Task<CustomerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
