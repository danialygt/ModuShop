
using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Cart.Application.Abstractions;
using ModuShop.Modules.Cart.Application.Queries.GetCart;
using ModuShop.Modules.Cart.Domain.Entities;

namespace ModuShop.Modules.Cart.Infrastructure.Persistence;

public sealed class ShoppingCartRepository : IShoppingCartRepository
{
    private readonly CartDbContext _db;

    public ShoppingCartRepository(CartDbContext db) => _db = db;

    public Task<ShoppingCart?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.ShoppingCarts.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<ShoppingCart?> GetActiveByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
        => _db.ShoppingCarts.Include(x => x.Items)
            .Where(x => x.CustomerId == customerId && x.ExpiresAtUtc > DateTime.UtcNow)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(ShoppingCart cart, CancellationToken cancellationToken = default)
        => await _db.ShoppingCarts.AddAsync(cart, cancellationToken);
}

public sealed class CartUnitOfWork : ICartUnitOfWork
{
    private readonly CartDbContext _db;

    public CartUnitOfWork(CartDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class CartReadStore : ICartReadStore
{
    private readonly CartDbContext _db;

    public CartReadStore(CartDbContext db) => _db = db;

    public async Task<CartDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cart = await _db.ShoppingCarts.AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (cart is null)
            return null;

        return new CartDto(
            cart.Id,
            cart.CustomerId,
            cart.ExpiresAtUtc,
            cart.IsExpired,
            cart.TotalAmount.Amount,
            cart.TotalAmount.Currency,
            cart.Items.Select(i => new CartItemDto(
                i.ProductId,
                i.SellerId,
                i.ProductName,
                i.Quantity,
                i.UnitPriceSnapshot.Amount,
                i.UnitPriceSnapshot.Currency,
                i.LineTotal.Amount)).ToList());
    }
}
