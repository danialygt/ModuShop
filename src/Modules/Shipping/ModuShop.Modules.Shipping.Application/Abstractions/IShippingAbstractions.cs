using ModuShop.Modules.Shipping.Application.Queries.GetShipping;
using ModuShop.Modules.Shipping.Domain.Entities;

namespace ModuShop.Modules.Shipping.Application.Abstractions;

public interface IShippingRepository
{
    Task<ShippingRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(ShippingRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IShippingUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IShippingReadStore
{
    Task<ShippingDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
