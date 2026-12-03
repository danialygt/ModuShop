using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Reporting.Application.Abstractions;
using ModuShop.Modules.Reporting.Infrastructure.Persistence;

namespace ModuShop.Modules.Reporting.Infrastructure;

public static class ReportingModuleDependencyInjection
{
    public static IServiceCollection AddReportingModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<ReportingDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "reporting");
            }));

        services.AddScoped<IReportingRepository, ReportingRepository>();
        services.AddScoped<IReportingUnitOfWork, ReportingUnitOfWork>();
        services.AddScoped<IReportingReadStore, ReportingReadStore>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<ReportingDbContext>()));

        return services;
    }
}
