using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Audit.Domain.Entities;

namespace ModuShop.Modules.Audit.Infrastructure.Persistence.Configurations;

public sealed class AuditRootConfiguration : IEntityTypeConfiguration<AuditRoot>
{
    public void Configure(EntityTypeBuilder<AuditRoot> builder)
    {
        builder.ToTable("AuditRoots", "audit");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
