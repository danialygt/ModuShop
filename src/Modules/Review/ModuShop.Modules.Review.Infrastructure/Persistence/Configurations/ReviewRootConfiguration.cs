using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Review.Domain.Entities;

namespace ModuShop.Modules.Review.Infrastructure.Persistence.Configurations;

public sealed class ReviewRootConfiguration : IEntityTypeConfiguration<ReviewRoot>
{
    public void Configure(EntityTypeBuilder<ReviewRoot> builder)
    {
        builder.ToTable("ReviewRoots", "review");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
