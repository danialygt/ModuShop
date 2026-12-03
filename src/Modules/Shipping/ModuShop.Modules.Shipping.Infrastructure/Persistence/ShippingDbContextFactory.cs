using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Shipping.Infrastructure.Persistence;

namespace ModuShop.Modules.Shipping.Infrastructure.Persistence;

public sealed class ShippingDbContextFactory : IDesignTimeDbContextFactory<ShippingDbContext>
{
    public ShippingDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ShippingDbContext>()
            .UseSqlServer(
                "Server=localhost,1433;Database=ModuShop;User Id=sa;Password=Your_password123;TrustServerCertificate=True;",
                sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "shipping"))
            .Options;

        return new ShippingDbContext(options, new DesignTimePublisher());
    }
}
