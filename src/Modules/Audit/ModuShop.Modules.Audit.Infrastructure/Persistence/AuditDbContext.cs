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

    public DbSet<AuditEntry> Entries => Set<AuditEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AuditEntry>(b =>
        {
            b.ToTable("AuditEntries", "audit");
            b.HasKey(x => x.Id);
            b.Property(x => x.EventType).HasMaxLength(120).IsRequired();
            b.Property(x => x.AggregateType).HasMaxLength(120).IsRequired();
            b.Property(x => x.PayloadJson).HasMaxLength(8000).IsRequired();
            b.HasIndex(x => new { x.AggregateType, x.AggregateId });
            b.HasIndex(x => x.OccurredAtUtc);
            b.Ignore(x => x.DomainEvents);
        });
    }
}
