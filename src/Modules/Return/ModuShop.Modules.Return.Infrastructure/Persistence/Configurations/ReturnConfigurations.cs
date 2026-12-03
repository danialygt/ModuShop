using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Return.Domain.Entities;
using ModuShop.Modules.Return.Domain.Sagas;

namespace ModuShop.Modules.Return.Infrastructure.Persistence.Configurations;

public sealed class ReturnRequestConfiguration : IEntityTypeConfiguration<ReturnRequest>
{
    public void Configure(EntityTypeBuilder<ReturnRequest> builder)
    {
        builder.ToTable("ReturnRequests", "returning");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(x => x.Reason).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.RejectionReason).HasMaxLength(1000);
        builder.Property(x => x.InspectionNotes).HasMaxLength(2000);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.OwnsOne(x => x.RefundAmount, money =>
        {
            money.Property(m => m.Amount).HasColumnName("RefundAmount").HasPrecision(18, 2);
            money.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3);
        });
        builder.OwnsMany(x => x.Lines, lines =>
        {
            lines.ToTable("ReturnLines", "returning");
            lines.WithOwner().HasForeignKey("ReturnRequestId");
            lines.Property<Guid>("Id");
            lines.HasKey("Id");
            lines.Property(l => l.ProductId).IsRequired();
            lines.Property(l => l.Quantity).IsRequired();
            lines.OwnsOne(l => l.UnitPrice, money =>
            {
                money.Property(m => m.Amount).HasColumnName("UnitPrice").HasPrecision(18, 2);
                money.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3);
            });
        });
        builder.Navigation(x => x.Lines).HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class ReturnSagaConfiguration : IEntityTypeConfiguration<ReturnSaga>
{
    public void Configure(EntityTypeBuilder<ReturnSaga> builder)
    {
        builder.ToTable("ReturnSagas", "returning");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.State).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(x => x.FailureReason).HasMaxLength(1000);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => x.ReturnId).IsUnique();
    }
}
