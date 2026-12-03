using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Promotion.Domain.Entities;

namespace ModuShop.Modules.Promotion.Infrastructure.Persistence.Configurations;

public sealed class PromotionRootConfiguration : IEntityTypeConfiguration<PromotionRoot>
{
    public void Configure(EntityTypeBuilder<PromotionRoot> builder)
    {
        builder.ToTable("PromotionRoots", "promotion");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.DiscountType).HasConversion<string>().HasMaxLength(50);
        builder.Property(x => x.DiscountValue).HasPrecision(18, 4);
        builder.Property(x => x.CreatedAtUtc).IsRequired();
        builder.Property(x => x.UsageLimit);
        builder.Property(x => x.UsageCount).IsRequired();
        builder.Property(x => x.ExpiresAtUtc);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.Ignore(x => x.DomainEvents);

        builder.OwnsOne(x => x.MinimumOrderAmount, money =>
        {
            money.Property(m => m.Amount).HasColumnName("MinOrderAmount").HasPrecision(18, 2);
            money.Property(m => m.Currency).HasColumnName("MinOrderCurrency").HasMaxLength(3);
        });

        builder.OwnsOne(x => x.MaximumDiscountAmount, money =>
        {
            money.Property(m => m.Amount).HasColumnName("MaxDiscountAmount").HasPrecision(18, 2);
            money.Property(m => m.Currency).HasColumnName("MaxDiscountCurrency").HasMaxLength(3);
        });
    }
}
