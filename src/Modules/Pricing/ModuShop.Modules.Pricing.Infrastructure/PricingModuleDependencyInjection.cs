using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Pricing.Application.Abstractions;
using ModuShop.Modules.Pricing.Infrastructure.Persistence;

namespace ModuShop.Modules.Pricing.Infrastructure;

public static class PricingModuleDependencyInjection
{
    public static IServiceCollection AddPricingModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<PricingDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "pricing");
            }));

        services.AddScoped<IPricingRepository, PricingRepository>();
        services.AddScoped<IPricingUnitOfWork, PricingUnitOfWork>();
        services.AddScoped<IPricingReadStore, PricingReadStore>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<PricingDbContext>()));

        return services;
    }
}
