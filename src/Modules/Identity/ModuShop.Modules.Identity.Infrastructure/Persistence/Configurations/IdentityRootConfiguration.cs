using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Identity.Domain.Entities;

namespace ModuShop.Modules.Identity.Infrastructure.Persistence.Configurations;

public sealed class IdentityRootConfiguration : IEntityTypeConfiguration<IdentityRoot>
{
    public void Configure(EntityTypeBuilder<IdentityRoot> builder)
    {
        builder.ToTable("IdentityRoots", "identity");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
