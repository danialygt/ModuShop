using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Payment.Domain.Entities;

namespace ModuShop.Modules.Payment.Infrastructure.Persistence.Configurations;

public sealed class PaymentRootConfiguration : IEntityTypeConfiguration<PaymentRoot>
{
    public void Configure(EntityTypeBuilder<PaymentRoot> builder)
    {
        builder.ToTable("PaymentRoots", "payment");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
