using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Inventory.Domain.Entities;

namespace ModuShop.Modules.Inventory.Infrastructure.Persistence;

public sealed class InventoryDbContext : ModuleDbContextBase
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "inventory";

    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<StockReservation> StockReservations => Set<StockReservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventoryDbContext).Assembly);
    }
}
