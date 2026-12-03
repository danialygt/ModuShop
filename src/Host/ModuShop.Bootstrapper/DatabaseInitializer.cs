using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.Identity.Infrastructure.Persistence;

namespace ModuShop.Bootstrapper;

/// <summary>
/// Applies per-module EF migrations in Development.
/// Production should run the same migrations via a controlled release pipeline — never silent destructive reset.
/// </summary>
public static class DatabaseInitializer
{
    public static async Task InitializeDevelopmentDatabasesAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return;

        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseInitializer");

        var contexts = scope.ServiceProvider.GetServices<DbContext>()
            .OfType<ModuleDbContextBase>()
            .GroupBy(c => c.GetType())
            .Select(g => g.First())
            .Cast<DbContext>()
            .ToList();

        foreach (var contextType in DiscoverModuleDbContextTypes())
        {
            if (scope.ServiceProvider.GetService(contextType) is ModuleDbContextBase ctx &&
                contexts.All(c => c.GetType() != contextType))
            {
                contexts.Add(ctx);
            }
        }

        if (scope.ServiceProvider.GetService<IdentityDbContext>() is { } identityDb &&
            contexts.All(c => c is not IdentityDbContext))
        {
            contexts.Add(identityDb);
        }

        foreach (var db in contexts)
        {
            try
            {
                var pending = (await db.Database.GetPendingMigrationsAsync()).ToList();
                if (pending.Count > 0)
                {
                    await db.Database.MigrateAsync();
                    logger.LogInformation(
                        "Applied {Count} migration(s) for {Context}: {Migrations}",
                        pending.Count,
                        db.GetType().Name,
                        string.Join(", ", pending));
                }
                else if (!(await db.Database.GetAppliedMigrationsAsync()).Any())
                {
                    // No migrations assembly content yet — fall back for local explorers.
                    await db.Database.EnsureCreatedAsync();
                    logger.LogInformation("Ensured schema (no migrations) for {Context}", db.GetType().Name);
                }
                else
                {
                    logger.LogInformation("Schema up-to-date for {Context}", db.GetType().Name);
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not migrate schema for {Context}. Is SQL Server running?", db.GetType().Name);
            }
        }
    }

    private static IEnumerable<Type> DiscoverModuleDbContextTypes()
        => AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a =>
            {
                try { return a.GetTypes(); }
                catch { return Array.Empty<Type>(); }
            })
            .Where(t => t.IsClass && !t.IsAbstract && typeof(ModuleDbContextBase).IsAssignableFrom(t));
}
