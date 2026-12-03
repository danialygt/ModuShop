using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Pricing.Domain.Entities;

namespace ModuShop.Modules.Pricing.Infrastructure.Persistence.Configurations;

public sealed class PricingRootConfiguration : IEntityTypeConfiguration<PricingRoot>
{
    public void Configure(EntityTypeBuilder<PricingRoot> builder)
    {
        builder.ToTable("PricingRoots", "pricing");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
