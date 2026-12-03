using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Inventory.Domain.Entities;

namespace ModuShop.Modules.Inventory.Infrastructure.Persistence.Configurations;

public sealed class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable("StockItems", "inventory");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.ProductId).IsUnique();
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.Ignore(x => x.QuantityAvailable);
        builder.Ignore(x => x.DomainEvents);

        builder.HasMany(x => x.Reservations)
            .WithOne()
            .HasForeignKey(x => x.StockItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation("Reservations").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class StockReservationConfiguration : IEntityTypeConfiguration<StockReservation>
{
    public void Configure(EntityTypeBuilder<StockReservation> builder)
    {
        builder.ToTable("StockReservations", "inventory");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        builder.HasIndex(x => x.Id).IsUnique();
    }
}
