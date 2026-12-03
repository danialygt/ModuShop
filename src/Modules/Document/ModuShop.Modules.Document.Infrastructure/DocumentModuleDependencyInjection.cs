using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Document.Application.Abstractions;
using ModuShop.Modules.Document.Infrastructure.Persistence;
using ModuShop.Modules.Document.Infrastructure.Storage;

namespace ModuShop.Modules.Document.Infrastructure;

public static class DocumentModuleDependencyInjection
{
    public static IServiceCollection AddDocumentModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<DocumentDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "document");
            }));

        var provider = configuration["DocumentStorage:Provider"] ?? "Local";
        if (string.Equals(provider, "Minio", StringComparison.OrdinalIgnoreCase))
            services.AddSingleton<IObjectStorage, MinioObjectStorage>();
        else
            services.AddSingleton<IObjectStorage, LocalFileObjectStorage>();

        services.AddScoped<IDocumentModuleApi, DocumentModuleApi>();
        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<DocumentDbContext>()));

        return services;
    }
}
