using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Accounting.Domain.Entities;

namespace ModuShop.Modules.Accounting.Infrastructure.Persistence.Configurations;

public sealed class AccountingRootConfiguration : IEntityTypeConfiguration<AccountingRoot>
{
    public void Configure(EntityTypeBuilder<AccountingRoot> builder)
    {
        builder.ToTable("AccountingRoots", "accounting");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
