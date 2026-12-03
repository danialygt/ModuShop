using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Catalog.Application.Abstractions;
using ModuShop.Modules.Catalog.Infrastructure.Persistence;

namespace ModuShop.Modules.Catalog.Infrastructure;

public static class CatalogModuleDependencyInjection
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<CatalogDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "catalog");
            }));

        services.AddMemoryCache();
        if (configuration.GetValue("Redis:Enabled", false))
        {
            var redis = configuration["Redis:Configuration"] ?? "localhost:6379";
            services.AddStackExchangeRedisCache(options => options.Configuration = redis);
        }

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICatalogUnitOfWork, CatalogUnitOfWork>();
        services.AddScoped<CatalogReadStore>();
        services.AddScoped<ICatalogReadStore>(sp =>
        {
            var inner = sp.GetRequiredService<CatalogReadStore>();
            var memory = sp.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>();
            var config = sp.GetRequiredService<IConfiguration>();
            var distributed = sp.GetService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>();
            return new CachingCatalogReadStore(inner, memory, config, distributed);
        });
        services.AddScoped<ICatalogModuleApi, CatalogModuleApi>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<CatalogDbContext>()));

        return services;
    }
}
