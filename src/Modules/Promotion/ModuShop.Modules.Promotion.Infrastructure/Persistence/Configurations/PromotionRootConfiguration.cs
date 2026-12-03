using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Promotion.Domain.Entities;

namespace ModuShop.Modules.Promotion.Infrastructure.Persistence.Configurations;

public sealed class PromotionRootConfiguration : IEntityTypeConfiguration<PromotionRoot>
{
    public void Configure(EntityTypeBuilder<PromotionRoot> builder)
    {
        builder.ToTable("PromotionRoots", "promotion");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
