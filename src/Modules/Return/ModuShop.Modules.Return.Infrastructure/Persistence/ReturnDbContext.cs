using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Return.Domain.Entities;

namespace ModuShop.Modules.Return.Infrastructure.Persistence;

public sealed class ReturnDbContext : ModuleDbContextBase
{
    public ReturnDbContext(DbContextOptions<ReturnDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "returning";

    public DbSet<ReturnRoot> Roots => Set<ReturnRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReturnDbContext).Assembly);
    }
}
