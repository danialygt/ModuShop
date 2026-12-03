using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Customer.Domain.Entities;

namespace ModuShop.Modules.Customer.Infrastructure.Persistence.Configurations;

public sealed class CustomerRootConfiguration : IEntityTypeConfiguration<CustomerRoot>
{
    public void Configure(EntityTypeBuilder<CustomerRoot> builder)
    {
        builder.ToTable("CustomerRoots", "customer");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
