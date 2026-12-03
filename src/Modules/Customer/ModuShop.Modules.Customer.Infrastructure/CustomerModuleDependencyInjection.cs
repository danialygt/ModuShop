using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Customer.Application.Abstractions;
using ModuShop.Modules.Customer.Infrastructure.Persistence;

namespace ModuShop.Modules.Customer.Infrastructure;

public static class CustomerModuleDependencyInjection
{
    public static IServiceCollection AddCustomerModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<CustomerDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "customer");
            }));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICustomerUnitOfWork, CustomerUnitOfWork>();
        services.AddScoped<ICustomerReadStore, CustomerReadStore>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<CustomerDbContext>()));

        return services;
    }
}
