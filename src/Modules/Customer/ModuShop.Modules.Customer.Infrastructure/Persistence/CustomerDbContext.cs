using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Customer.Domain.Entities;

namespace ModuShop.Modules.Customer.Infrastructure.Persistence;

public sealed class CustomerDbContext : ModuleDbContextBase
{
    public CustomerDbContext(DbContextOptions<CustomerDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "customer";

    public DbSet<CustomerRoot> Roots => Set<CustomerRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CustomerDbContext).Assembly);
    }
}
