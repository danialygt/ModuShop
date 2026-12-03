using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Reporting.Domain.Entities;

namespace ModuShop.Modules.Reporting.Infrastructure.Persistence;

public sealed class ReportingDbContext : ModuleDbContextBase
{
    public ReportingDbContext(DbContextOptions<ReportingDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "reporting";

    public DbSet<ReportingRoot> Roots => Set<ReportingRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReportingDbContext).Assembly);
    }
}
