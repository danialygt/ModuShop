
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Order.Domain.Entities;
using ModuShop.Modules.Order.Domain.Sagas;
using OrderAggregate = ModuShop.Modules.Order.Domain.Entities.CustomerOrder;

namespace ModuShop.Modules.Order.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<OrderAggregate>
{
    public void Configure(EntityTypeBuilder<OrderAggregate> builder)
    {
        builder.ToTable("Orders", "order");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(x => x.CancellationReason).HasMaxLength(500);
        builder.Property(x => x.DiscountCode).HasMaxLength(50);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.Ignore(x => x.DomainEvents);
        builder.Ignore(x => x.Items);

        builder.OwnsOne(x => x.TotalAmount, money =>
        {
            money.Property(m => m.Amount).HasColumnName("TotalAmount").HasPrecision(18, 2);
            money.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3);
        });

        builder.OwnsOne(x => x.DiscountAmount, money =>
        {
            money.Property(m => m.Amount).HasColumnName("DiscountAmount").HasPrecision(18, 2);
            money.Property(m => m.Currency).HasColumnName("DiscountCurrency").HasMaxLength(3);
        });

        builder.HasMany(x => x.SellerGroups)
            .WithOne()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.SellerGroups).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class SellerOrderGroupConfiguration : IEntityTypeConfiguration<SellerOrderGroup>
{
    public void Configure(EntityTypeBuilder<SellerOrderGroup> builder)
    {
        builder.ToTable("SellerOrderGroups", "order");
        builder.HasKey(x => x.Id);
        builder.OwnsOne(x => x.Subtotal, money =>
        {
            money.Property(m => m.Amount).HasColumnName("Subtotal").HasPrecision(18, 2);
            money.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3);
        });

        builder.HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey(x => x.SellerOrderGroupId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems", "order");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ProductName).HasMaxLength(300).IsRequired();
        builder.Ignore(x => x.LineTotal);
        builder.OwnsOne(x => x.UnitPrice, money =>
        {
            money.Property(m => m.Amount).HasColumnName("UnitPrice").HasPrecision(18, 2);
            money.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3);
        });
    }
}

public sealed class CheckoutSagaConfiguration : IEntityTypeConfiguration<CheckoutSaga>
{
    public void Configure(EntityTypeBuilder<CheckoutSaga> builder)
    {
        builder.ToTable("CheckoutSagas", "order");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.State).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(x => x.Currency).HasMaxLength(3).IsRequired();
        builder.Property(x => x.TotalAmount).HasPrecision(18, 2);
        builder.Property(x => x.FailureReason).HasMaxLength(1000);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => x.OrderId);

        builder.OwnsMany(x => x.Reservations, reservations =>
        {
            reservations.ToTable("CheckoutSagaReservations", "order");
            reservations.WithOwner().HasForeignKey("CheckoutSagaId");
            reservations.Property<Guid>("Id");
            reservations.HasKey("Id");
            reservations.Property(r => r.ProductId).IsRequired();
            reservations.Property(r => r.ReservationId).IsRequired();
            reservations.Property(r => r.Quantity).IsRequired();
        });

        builder.Navigation(x => x.Reservations).HasField("_reservations").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
