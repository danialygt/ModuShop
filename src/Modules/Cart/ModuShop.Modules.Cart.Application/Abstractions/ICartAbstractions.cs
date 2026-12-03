
using ModuShop.Modules.Cart.Application.Queries.GetCart;
using ModuShop.Modules.Cart.Domain.Entities;

namespace ModuShop.Modules.Cart.Application.Abstractions;

public interface IShoppingCartRepository
{
    Task<ShoppingCart?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ShoppingCart?> GetActiveByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task AddAsync(ShoppingCart cart, CancellationToken cancellationToken = default);
}

public interface ICartUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ICartReadStore
{
    Task<CartDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
