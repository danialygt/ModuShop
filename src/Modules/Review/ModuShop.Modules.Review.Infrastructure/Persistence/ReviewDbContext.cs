using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Review.Domain.Entities;

namespace ModuShop.Modules.Review.Infrastructure.Persistence;

public sealed class ReviewDbContext : ModuleDbContextBase
{
    public ReviewDbContext(DbContextOptions<ReviewDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "review";

    public DbSet<ReviewRoot> Roots => Set<ReviewRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReviewDbContext).Assembly);
    }
}
