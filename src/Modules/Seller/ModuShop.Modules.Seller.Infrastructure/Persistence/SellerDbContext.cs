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

    public DbSet<SellerStore> Sellers => Set<SellerStore>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SellerStore>(b =>
        {
            b.ToTable("Sellers", "seller");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.OwnerUserId);
            b.HasIndex(x => x.Slug).IsUnique();
            b.Property(x => x.StoreName).HasMaxLength(200).IsRequired();
            b.Property(x => x.Slug).HasMaxLength(200).IsRequired();
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
            b.Ignore(x => x.DomainEvents);
        });
    }
}
