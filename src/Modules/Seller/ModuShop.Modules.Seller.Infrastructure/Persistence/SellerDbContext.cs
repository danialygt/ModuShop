using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Seller.Domain.Entities;

namespace ModuShop.Modules.Seller.Infrastructure.Persistence;

public sealed class SellerDbContext : ModuleDbContextBase
{
    public SellerDbContext(DbContextOptions<SellerDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "seller";

    public DbSet<SellerRoot> Roots => Set<SellerRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SellerDbContext).Assembly);
    }
}
