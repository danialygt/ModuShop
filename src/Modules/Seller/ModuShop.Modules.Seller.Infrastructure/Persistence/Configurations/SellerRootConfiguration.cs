using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Seller.Domain.Entities;

namespace ModuShop.Modules.Seller.Infrastructure.Persistence.Configurations;

public sealed class SellerRootConfiguration : IEntityTypeConfiguration<SellerRoot>
{
    public void Configure(EntityTypeBuilder<SellerRoot> builder)
    {
        builder.ToTable("SellerRoots", "seller");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
