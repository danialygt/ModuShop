using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Order.Domain.Entities;

namespace ModuShop.Modules.Order.Infrastructure.Persistence.Configurations;

public sealed class OrderRootConfiguration : IEntityTypeConfiguration<OrderRoot>
{
    public void Configure(EntityTypeBuilder<OrderRoot> builder)
    {
        builder.ToTable("OrderRoots", "order");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
