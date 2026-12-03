using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Return.Domain.Entities;

namespace ModuShop.Modules.Return.Infrastructure.Persistence.Configurations;

public sealed class ReturnRootConfiguration : IEntityTypeConfiguration<ReturnRoot>
{
    public void Configure(EntityTypeBuilder<ReturnRoot> builder)
    {
        builder.ToTable("ReturnRoots", "returning");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
