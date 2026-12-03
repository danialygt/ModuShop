using ModuShop.Modules.Cart.Application.Queries.GetCart;
using ModuShop.Modules.Cart.Domain.Entities;

namespace ModuShop.Modules.Cart.Application.Abstractions;

public interface ICartRepository
{
    Task<CartRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(CartRoot aggregate, CancellationToken cancellationToken = default);
}

public interface ICartUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ICartReadStore
{
    Task<CartDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
