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

    public DbSet<ProductReview> Reviews => Set<ProductReview>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProductReview>(b =>
        {
            b.ToTable("ProductReviews", "review");
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.Body).HasMaxLength(4000);
            b.HasIndex(x => new { x.ProductId, x.CustomerId });
            b.Ignore(x => x.DomainEvents);
        });
    }
}
