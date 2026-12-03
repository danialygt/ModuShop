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

    public DbSet<NotificationRoot> Roots => Set<NotificationRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NotificationDbContext).Assembly);
    }
}
