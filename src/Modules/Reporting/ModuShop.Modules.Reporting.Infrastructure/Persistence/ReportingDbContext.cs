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

    public DbSet<DailySalesSnapshot> DailySales => Set<DailySalesSnapshot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<DailySalesSnapshot>(b =>
        {
            b.ToTable("DailySalesSnapshots", "reporting");
            b.HasKey(x => x.Id);
            b.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            b.Property(x => x.GrossAmount).HasPrecision(18, 2);
            b.HasIndex(x => new { x.DayUtc, x.Currency }).IsUnique();
            b.Ignore(x => x.DomainEvents);
        });
    }
}
