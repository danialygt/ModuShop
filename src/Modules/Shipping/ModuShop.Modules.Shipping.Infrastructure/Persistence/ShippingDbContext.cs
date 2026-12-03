using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Shipping.Domain.Entities;

namespace ModuShop.Modules.Shipping.Infrastructure.Persistence;

public sealed class ShippingDbContext : ModuleDbContextBase
{
    public ShippingDbContext(DbContextOptions<ShippingDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "shipping";

    public DbSet<ShippingRoot> Roots => Set<ShippingRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShippingDbContext).Assembly);
    }
}
