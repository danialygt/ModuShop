using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;

namespace ModuShop.Bootstrapper;

/// <summary>
/// Development-friendly schema bootstrap.
/// Production should use explicit EF migrations per module — never silent destructive migrate.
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
            .ToList();

        // Also include any module DbContexts registered but not discovered via ModuleDbContextBase service list.
        foreach (var contextType in DiscoverDbContextTypes())
        {
            if (scope.ServiceProvider.GetService(contextType) is ModuleDbContextBase ctx &&
                contexts.All(c => c.GetType() != contextType))
            {
                contexts.Add(ctx);
            }
        }

        foreach (var db in contexts)
        {
            try
            {
                await db.Database.EnsureCreatedAsync();
                logger.LogInformation("Ensured schema for {Context}", db.GetType().Name);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not ensure schema for {Context}. Is SQL Server running?", db.GetType().Name);
            }
        }
    }

    private static IEnumerable<Type> DiscoverDbContextTypes()
        => AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a =>
            {
                try { return a.GetTypes(); }
                catch { return Array.Empty<Type>(); }
            })
            .Where(t => t.IsClass && !t.IsAbstract && typeof(ModuleDbContextBase).IsAssignableFrom(t));
}
