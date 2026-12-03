using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Cart.Application.Abstractions;
using ModuShop.Modules.Cart.Application.Queries.GetCart;
using ModuShop.Modules.Cart.Domain.Entities;
using ModuShop.Modules.Cart.Infrastructure.Persistence;

namespace ModuShop.Modules.Cart.Infrastructure.Persistence;

public sealed class CartRepository : ICartRepository
{
    private readonly CartDbContext _db;

    public CartRepository(CartDbContext db) => _db = db;

    public Task<CartRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(CartRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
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
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new CartDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
