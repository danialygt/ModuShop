using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Identity.Domain.Entities;

namespace ModuShop.Modules.Identity.Infrastructure.Persistence;

public sealed class IdentityDbContext : ModuleDbContextBase
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "identity";

    public DbSet<IdentityRoot> Roots => Set<IdentityRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
    }
}
