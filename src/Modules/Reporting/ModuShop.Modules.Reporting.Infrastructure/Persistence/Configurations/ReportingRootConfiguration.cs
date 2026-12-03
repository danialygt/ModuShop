using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Reporting.Domain.Entities;

namespace ModuShop.Modules.Reporting.Infrastructure.Persistence.Configurations;

public sealed class ReportingRootConfiguration : IEntityTypeConfiguration<ReportingRoot>
{
    public void Configure(EntityTypeBuilder<ReportingRoot> builder)
    {
        builder.ToTable("ReportingRoots", "reporting");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
