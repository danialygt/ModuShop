using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Promotion.Domain.Entities;

namespace ModuShop.Modules.Promotion.Infrastructure.Persistence;

public sealed class PromotionDbContext : ModuleDbContextBase
{
    public PromotionDbContext(DbContextOptions<PromotionDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "promotion";

    public DbSet<PromotionRoot> Roots => Set<PromotionRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PromotionDbContext).Assembly);
    }
}
