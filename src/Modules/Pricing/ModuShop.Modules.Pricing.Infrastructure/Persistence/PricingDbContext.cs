
using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Pricing.Domain.Entities;

namespace ModuShop.Modules.Pricing.Infrastructure.Persistence;

public sealed class PricingDbContext : ModuleDbContextBase
{
    public PricingDbContext(DbContextOptions<PricingDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "pricing";

    public DbSet<ProductPrice> ProductPrices => Set<ProductPrice>();
    public DbSet<PriceHistoryEntry> PriceHistory => Set<PriceHistoryEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PricingDbContext).Assembly);
    }
}
