
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Cart.Application.Abstractions;
using ModuShop.Modules.Cart.Infrastructure.Persistence;

namespace ModuShop.Modules.Cart.Infrastructure;

public static class CartModuleDependencyInjection
{
    public static IServiceCollection AddCartModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<CartDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "cart");
            }));

        services.AddScoped<IShoppingCartRepository, ShoppingCartRepository>();
        services.AddScoped<ICartUnitOfWork, CartUnitOfWork>();
        services.AddScoped<ICartReadStore, CartReadStore>();
        services.AddScoped<ICartModuleApi, CartModuleApi>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<CartDbContext>()));

        return services;
    }
}
