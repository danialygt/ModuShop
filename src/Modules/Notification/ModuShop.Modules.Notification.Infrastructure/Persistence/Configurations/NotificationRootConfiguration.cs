using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.Notification.Domain.Entities;

namespace ModuShop.Modules.Notification.Infrastructure.Persistence.Configurations;

public sealed class NotificationRootConfiguration : IEntityTypeConfiguration<NotificationRoot>
{
    public void Configure(EntityTypeBuilder<NotificationRoot> builder)
    {
        builder.ToTable("NotificationRoots", "notification");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
