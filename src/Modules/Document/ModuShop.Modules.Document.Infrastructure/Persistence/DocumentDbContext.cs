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

    public DbSet<DocumentRoot> Roots => Set<DocumentRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DocumentDbContext).Assembly);
    }
}
