using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Order.Application.Abstractions;
using ModuShop.Modules.Order.Application.Checkout;
using ModuShop.Modules.Order.Infrastructure.Checkout;
using ModuShop.Modules.Order.Infrastructure.Persistence;

namespace ModuShop.Modules.Order.Infrastructure;

public static class OrderModuleDependencyInjection
{
    public static IServiceCollection AddOrderModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<OrderDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "order");
            }));

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICheckoutSagaRepository, CheckoutSagaRepository>();
        services.AddScoped<IOrderUnitOfWork, OrderUnitOfWork>();
        services.AddScoped<IOrderReadStore, OrderReadStore>();
        services.AddScoped<ICheckoutProcessManager, CheckoutProcessManager>();
        services.AddScoped<IOrderModuleApi, OrderModuleApi>();
        services.AddScoped<IIntegrationEventHandler, PaymentSucceededCheckoutHandler>();
        services.AddScoped<IIntegrationEventHandler, PaymentFailedCheckoutHandler>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<OrderDbContext>()));

        return services;
    }
}
