using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Shipping.Application.Abstractions;
using ModuShop.Modules.Shipping.Infrastructure.Persistence;

namespace ModuShop.Modules.Shipping.Infrastructure;

public static class ShippingModuleDependencyInjection
{
    public static IServiceCollection AddShippingModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<ShippingDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "shipping");
            }));

        services.AddScoped<IShippingRepository, ShippingRepository>();
        services.AddScoped<IShippingUnitOfWork, ShippingUnitOfWork>();
        services.AddScoped<IShippingReadStore, ShippingReadStore>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<ShippingDbContext>()));

        return services;
    }
}
