using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Seller.Application.Abstractions;
using ModuShop.Modules.Seller.Infrastructure.Persistence;

namespace ModuShop.Modules.Seller.Infrastructure;

public static class SellerModuleDependencyInjection
{
    public static IServiceCollection AddSellerModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<SellerDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "seller");
            }));

        services.AddScoped<ISellerRepository, SellerRepository>();
        services.AddScoped<ISellerUnitOfWork, SellerUnitOfWork>();
        services.AddScoped<ISellerReadStore, SellerReadStore>();
        services.AddScoped<ISellerModuleApi, SellerModuleApi>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<SellerDbContext>()));

        return services;
    }
}
