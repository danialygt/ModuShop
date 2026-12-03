
using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Order.Domain.Entities;
using ModuShop.Modules.Order.Domain.Sagas;
using OrderAggregate = ModuShop.Modules.Order.Domain.Entities.CustomerOrder;

namespace ModuShop.Modules.Order.Infrastructure.Persistence;

public sealed class OrderDbContext : ModuleDbContextBase
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "order";

    public DbSet<OrderAggregate> Orders => Set<OrderAggregate>();
    public DbSet<SellerOrderGroup> SellerOrderGroups => Set<SellerOrderGroup>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<CheckoutSaga> CheckoutSagas => Set<CheckoutSaga>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderDbContext).Assembly);
    }
}
