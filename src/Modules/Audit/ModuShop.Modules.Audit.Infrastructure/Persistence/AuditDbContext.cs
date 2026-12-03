using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Audit.Domain.Entities;

namespace ModuShop.Modules.Audit.Infrastructure.Persistence;

public sealed class AuditDbContext : ModuleDbContextBase
{
    public AuditDbContext(DbContextOptions<AuditDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "audit";

    public DbSet<AuditRoot> Roots => Set<AuditRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AuditDbContext).Assembly);
    }
}
