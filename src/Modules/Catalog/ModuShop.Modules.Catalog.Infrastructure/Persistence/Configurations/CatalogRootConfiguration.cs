using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Catalog.Domain.Entities;

namespace ModuShop.Modules.Catalog.Infrastructure.Persistence.Configurations;

public sealed class CatalogRootConfiguration : IEntityTypeConfiguration<CatalogRoot>
{
    public void Configure(EntityTypeBuilder<CatalogRoot> builder)
    {
        builder.ToTable("CatalogRoots", "catalog");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
