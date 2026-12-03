using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Review.Application.Abstractions;
using ModuShop.Modules.Review.Infrastructure.Persistence;

namespace ModuShop.Modules.Review.Infrastructure;

public static class ReviewModuleDependencyInjection
{
    public static IServiceCollection AddReviewModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<ReviewDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "review");
            }));

        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IReviewUnitOfWork, ReviewUnitOfWork>();
        services.AddScoped<IReviewReadStore, ReviewReadStore>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<ReviewDbContext>()));

        return services;
    }
}
