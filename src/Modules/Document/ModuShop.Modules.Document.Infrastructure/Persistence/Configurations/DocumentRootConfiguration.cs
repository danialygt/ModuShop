using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Document.Domain.Entities;

namespace ModuShop.Modules.Document.Infrastructure.Persistence.Configurations;

public sealed class DocumentRootConfiguration : IEntityTypeConfiguration<DocumentRoot>
{
    public void Configure(EntityTypeBuilder<DocumentRoot> builder)
    {
        builder.ToTable("DocumentRoots", "document");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
