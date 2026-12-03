using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Accounting.Domain.Entities;

namespace ModuShop.Modules.Accounting.Infrastructure.Persistence;

public sealed class AccountingDbContext : ModuleDbContextBase
{
    public AccountingDbContext(DbContextOptions<AccountingDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "accounting";

    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<JournalEntry>(b =>
        {
            b.ToTable("JournalEntries", "accounting");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.IdempotencyKey).IsUnique();
            b.Property(x => x.Description).HasMaxLength(500);
            b.Property(x => x.IdempotencyKey).HasMaxLength(200).IsRequired();
            b.Property(x => x.ReferenceType).HasMaxLength(100);
            b.Ignore(x => x.DomainEvents);
            b.HasMany(x => x.Lines).WithOne().HasForeignKey(x => x.JournalEntryId);
            b.Navigation(x => x.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<JournalLine>(b =>
        {
            b.ToTable("JournalLines", "accounting");
            b.HasKey(x => x.Id);
            b.Property(x => x.AccountCode).HasMaxLength(50).IsRequired();
            b.OwnsOne(x => x.Debit, m =>
            {
                m.Property(p => p.Amount).HasColumnName("DebitAmount").HasPrecision(18, 2);
                m.Property(p => p.Currency).HasColumnName("DebitCurrency").HasMaxLength(3);
            });
            b.OwnsOne(x => x.Credit, m =>
            {
                m.Property(p => p.Amount).HasColumnName("CreditAmount").HasPrecision(18, 2);
                m.Property(p => p.Currency).HasColumnName("CreditCurrency").HasMaxLength(3);
            });
        });
    }
}
