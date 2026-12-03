using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Accounting.Infrastructure.Persistence;

namespace ModuShop.Modules.Accounting.Infrastructure;

public static class AccountingModuleDependencyInjection
{
    public static IServiceCollection AddAccountingModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<AccountingDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "accounting");
            }));

        services.AddScoped<IAccountingModuleApi, AccountingModuleApi>();
        services.AddScoped<IIntegrationEventHandler, PaymentSucceededAccountingHandler>();
        services.AddScoped<IIntegrationEventHandler, ReturnApprovedAccountingHandler>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<AccountingDbContext>()));

        return services;
    }
}
