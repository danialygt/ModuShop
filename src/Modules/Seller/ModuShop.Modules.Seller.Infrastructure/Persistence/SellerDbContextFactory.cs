using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Seller.Infrastructure.Persistence;

namespace ModuShop.Modules.Seller.Infrastructure.Persistence;

public sealed class SellerDbContextFactory : IDesignTimeDbContextFactory<SellerDbContext>
{
    public SellerDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SellerDbContext>()
            .UseSqlServer(
                "Server=localhost,1433;Database=ModuShop;User Id=sa;Password=Your_password123;TrustServerCertificate=True;",
                sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "seller"))
            .Options;

        return new SellerDbContext(options, new DesignTimePublisher());
    }
}
