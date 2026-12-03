
using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Cart.Domain.Entities;

namespace ModuShop.Modules.Cart.Infrastructure.Persistence;

public sealed class CartDbContext : ModuleDbContextBase
{
    public CartDbContext(DbContextOptions<CartDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "cart";

    public DbSet<ShoppingCart> ShoppingCarts => Set<ShoppingCart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CartDbContext).Assembly);
    }
}
