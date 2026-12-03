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

    public DbSet<CustomerProfile> Customers => Set<CustomerProfile>();
    public DbSet<CustomerAddress> Addresses => Set<CustomerAddress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CustomerProfile>(b =>
        {
            b.ToTable("Customers", "customer");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.UserId).IsUnique();
            b.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            b.OwnsOne(x => x.Email, e => e.Property(p => p.Value).HasColumnName("Email").HasMaxLength(256).IsRequired());
            b.Ignore(x => x.DomainEvents);
            b.HasMany(x => x.Addresses).WithOne().HasForeignKey(x => x.CustomerId);
            b.Navigation(x => x.Addresses).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<CustomerAddress>(b =>
        {
            b.ToTable("Addresses", "customer");
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).HasMaxLength(100);
            b.Property(x => x.Line1).HasMaxLength(300).IsRequired();
            b.Property(x => x.City).HasMaxLength(100).IsRequired();
            b.Property(x => x.PostalCode).HasMaxLength(20);
        });
    }
}
