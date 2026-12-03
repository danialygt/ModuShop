using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Document.Domain.Entities;

namespace ModuShop.Modules.Document.Infrastructure.Persistence;

public sealed class DocumentDbContext : ModuleDbContextBase
{
    public DocumentDbContext(DbContextOptions<DocumentDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "document";

    public DbSet<StoredDocument> Documents => Set<StoredDocument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<StoredDocument>(b =>
        {
            b.ToTable("StoredDocuments", "document");
            b.HasKey(x => x.Id);
            b.Property(x => x.FileName).HasMaxLength(260).IsRequired();
            b.Property(x => x.ContentType).HasMaxLength(120).IsRequired();
            b.Property(x => x.StorageKey).HasMaxLength(500).IsRequired();
            b.HasIndex(x => x.StorageKey).IsUnique();
            b.Property(x => x.RelatedEntityType).HasMaxLength(100);
            b.Ignore(x => x.DomainEvents);
        });
    }
}
