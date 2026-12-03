using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Return.Infrastructure.Persistence;

namespace ModuShop.Modules.Return.Infrastructure.Persistence;

public sealed class ReturnDbContextFactory : IDesignTimeDbContextFactory<ReturnDbContext>
{
    public ReturnDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ReturnDbContext>()
            .UseSqlServer(
                "Server=localhost,1433;Database=ModuShop;User Id=sa;Password=Your_password123;TrustServerCertificate=True;",
                sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "returning"))
            .Options;

        return new ReturnDbContext(options, new DesignTimePublisher());
    }
}
