using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Inventory.Domain.Entities;

namespace ModuShop.Modules.Inventory.Infrastructure.Persistence.Configurations;

public sealed class InventoryRootConfiguration : IEntityTypeConfiguration<InventoryRoot>
{
    public void Configure(EntityTypeBuilder<InventoryRoot> builder)
    {
        builder.ToTable("InventoryRoots", "inventory");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
