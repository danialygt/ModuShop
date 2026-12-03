using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Notification.Domain.Entities;

namespace ModuShop.Modules.Notification.Infrastructure.Persistence;

public sealed class NotificationDbContext : ModuleDbContextBase
{
    public NotificationDbContext(DbContextOptions<NotificationDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "notification";

    public DbSet<NotificationMessage> Messages => Set<NotificationMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<NotificationMessage>(b =>
        {
            b.ToTable("Messages", "notification");
            b.HasKey(x => x.Id);
            b.Property(x => x.Channel).HasConversion<string>().HasMaxLength(20);
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            b.Property(x => x.TemplateKey).HasMaxLength(100).IsRequired();
            b.Property(x => x.PayloadJson).IsRequired();
            b.Property(x => x.LastError).HasMaxLength(1000);
            b.Ignore(x => x.DomainEvents);
        });
    }
}
