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

    public DbSet<AccountingRoot> Roots => Set<AccountingRoot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AccountingDbContext).Assembly);
    }
}
