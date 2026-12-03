using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Promotion.Application.Abstractions;
using ModuShop.Modules.Promotion.Infrastructure.Persistence;

namespace ModuShop.Modules.Promotion.Infrastructure;

public static class PromotionModuleDependencyInjection
{
    public static IServiceCollection AddPromotionModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<PromotionDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "promotion");
            }));

        services.AddScoped<IPromotionRepository, PromotionRepository>();
        services.AddScoped<IPromotionUnitOfWork, PromotionUnitOfWork>();
        services.AddScoped<IPromotionReadStore, PromotionReadStore>();
        services.AddScoped<IPromotionModuleApi, PromotionModuleApi>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<PromotionDbContext>()));

        return services;
    }
}
