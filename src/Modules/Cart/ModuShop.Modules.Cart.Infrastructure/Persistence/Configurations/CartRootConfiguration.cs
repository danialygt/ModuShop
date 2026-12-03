using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Cart.Domain.Entities;

namespace ModuShop.Modules.Cart.Infrastructure.Persistence.Configurations;

public sealed class CartRootConfiguration : IEntityTypeConfiguration<CartRoot>
{
    public void Configure(EntityTypeBuilder<CartRoot> builder)
    {
        builder.ToTable("CartRoots", "cart");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
