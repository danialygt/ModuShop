using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Accounting.Application.Abstractions;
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

        services.AddScoped<IAccountingRepository, AccountingRepository>();
        services.AddScoped<IAccountingUnitOfWork, AccountingUnitOfWork>();
        services.AddScoped<IAccountingReadStore, AccountingReadStore>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<AccountingDbContext>()));

        return services;
    }
}
