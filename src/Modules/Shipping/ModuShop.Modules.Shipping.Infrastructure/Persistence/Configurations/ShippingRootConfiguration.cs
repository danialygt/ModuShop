using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Shipping.Domain.Entities;

namespace ModuShop.Modules.Shipping.Infrastructure.Persistence.Configurations;

public sealed class ShippingRootConfiguration : IEntityTypeConfiguration<ShippingRoot>
{
    public void Configure(EntityTypeBuilder<ShippingRoot> builder)
    {
        builder.ToTable("ShippingRoots", "shipping");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
