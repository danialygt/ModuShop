using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Payment.Domain.Entities;

namespace ModuShop.Modules.Payment.Infrastructure.Persistence;

public sealed class PaymentDbContext : ModuleDbContextBase
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options, IPublisher publisher)
        : base(options, publisher)
    {
    }

    protected override string Schema => "payment";

    public DbSet<PaymentTransaction> Payments => Set<PaymentTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PaymentDbContext).Assembly);
    }
}
