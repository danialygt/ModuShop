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

    public DbSet<Shipment> Shipments => Set<Shipment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Shipment>(b =>
        {
            b.ToTable("Shipments", "shipping");
            b.HasKey(x => x.Id);
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            b.Property(x => x.TrackingNumber).HasMaxLength(100);
            b.Property(x => x.OrderItemIdsJson).HasMaxLength(4000).IsRequired();
            b.Ignore(x => x.DomainEvents);
            b.Ignore(x => x.OrderItemIds);
        });
    }
}
