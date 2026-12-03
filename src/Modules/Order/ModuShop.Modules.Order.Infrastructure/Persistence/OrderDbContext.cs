using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Order.Domain.Entities;

namespace ModuShop.Modules.Order.Infrastructure.Persistence;

public sealed class OrderDbContext : ModuleDbContextBase
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "order";

    public DbSet<OrderRoot> Roots => Set<OrderRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderDbContext).Assembly);
    }
}
