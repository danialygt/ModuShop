using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Review.Infrastructure.Persistence;

namespace ModuShop.Modules.Review.Infrastructure.Persistence;

public sealed class ReviewDbContextFactory : IDesignTimeDbContextFactory<ReviewDbContext>
{
    public ReviewDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ReviewDbContext>()
            .UseSqlServer(
                "Server=localhost,1433;Database=ModuShop;User Id=sa;Password=Your_password123;TrustServerCertificate=True;",
                sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "review"))
            .Options;

        return new ReviewDbContext(options, new DesignTimePublisher());
    }
}
