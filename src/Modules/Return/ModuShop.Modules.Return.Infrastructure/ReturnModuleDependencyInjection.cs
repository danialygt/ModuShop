using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Return.Application.Abstractions;
using ModuShop.Modules.Return.Application.Sagas;
using ModuShop.Modules.Return.Infrastructure.Persistence;

namespace ModuShop.Modules.Return.Infrastructure;

public static class ReturnModuleDependencyInjection
{
    public static IServiceCollection AddReturnModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<ReturnDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "returning");
            }));

        services.AddScoped<IReturnRepository, ReturnRepository>();
        services.AddScoped<IReturnSagaRepository, ReturnSagaRepository>();
        services.AddScoped<IReturnUnitOfWork, ReturnUnitOfWork>();
        services.AddScoped<IReturnReadStore, ReturnReadStore>();
        services.AddScoped<IReturnProcessManager, ReturnProcessManager>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<ReturnDbContext>()));

        return services;
    }
}
