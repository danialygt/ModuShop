using System.Reflection;
using FluentValidation;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Application.Behaviors;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.Accounting.Infrastructure;
using ModuShop.Modules.Audit.Infrastructure;
using ModuShop.Modules.Cart.Infrastructure;
using ModuShop.Modules.Catalog.Infrastructure;
using ModuShop.Modules.Customer.Infrastructure;
using ModuShop.Modules.Document.Infrastructure;
using ModuShop.Modules.Identity.Infrastructure;
using ModuShop.Modules.Inventory.Infrastructure;
using ModuShop.Modules.Notification.Infrastructure;
using ModuShop.Modules.Order.Infrastructure;
using ModuShop.Modules.Payment.Infrastructure;
using ModuShop.Modules.Pricing.Infrastructure;
using ModuShop.Modules.Promotion.Infrastructure;
using ModuShop.Modules.Reporting.Infrastructure;
using ModuShop.Modules.Return.Infrastructure;
using ModuShop.Modules.Review.Infrastructure;
using ModuShop.Modules.Seller.Infrastructure;
using ModuShop.Modules.Shipping.Infrastructure;

namespace ModuShop.Bootstrapper;

public static class ModuleRegistration
{
    public static IServiceCollection AddModuShop(this IServiceCollection services, IConfiguration configuration)
    {
        var applicationAssemblies = LoadApplicationAssemblies();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(applicationAssemblies);
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssemblies(applicationAssemblies);

        services.AddIdentityModule(configuration);
        services.AddCustomerModule(configuration);
        services.AddSellerModule(configuration);
        services.AddCatalogModule(configuration);
        services.AddPricingModule(configuration);
        services.AddPromotionModule(configuration);
        services.AddInventoryModule(configuration);
        services.AddCartModule(configuration);
        services.AddOrderModule(configuration);
        services.AddPaymentModule(configuration);
        services.AddShippingModule(configuration);
        services.AddReviewModule(configuration);
        services.AddReturnModule(configuration);
        services.AddAccountingModule(configuration);
        services.AddNotificationModule(configuration);
        services.AddDocumentModule(configuration);
        services.AddAuditModule(configuration);
        services.AddReportingModule(configuration);

        var hangfireCs = configuration.GetConnectionString("Hangfire")
            ?? configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Hangfire connection string missing.");

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(hangfireCs, new SqlServerStorageOptions
            {
                PrepareSchemaIfNecessary = true,
                SchemaName = "hangfire"
            }));
        services.AddHangfireServer();
        services.AddScoped<OutboxDispatcher>();

        services.AddHealthChecks();

        return services;
    }

    public static WebApplication UseModuShopJobs(this WebApplication app)
    {
        app.UseHangfireDashboard("/hangfire");
        RecurringJob.AddOrUpdate<OutboxDispatcher>(
            "outbox-dispatcher",
            d => d.DispatchPendingAsync(CancellationToken.None),
            "*/30 * * * * *");

        RecurringJob.AddOrUpdate<ModuShop.Modules.Inventory.Infrastructure.Jobs.ExpireReservationsJob>(
            "inventory-expire-reservations",
            job => job.ExecuteAsync(CancellationToken.None),
            Cron.Minutely);

        return app;
    }

    private static Assembly[] LoadApplicationAssemblies()
    {
        var root = Path.GetDirectoryName(typeof(ModuleRegistration).Assembly.Location)!;
        var files = Directory.GetFiles(root, "ModuShop.Modules.*.Application.dll");
        foreach (var file in files)
        {
            try { Assembly.LoadFrom(file); }
            catch { /* ignore unloadable */ }
        }

        return AppDomain.CurrentDomain.GetAssemblies()
            .Where(a =>
            {
                var name = a.GetName().Name;
                return name is not null
                       && name.StartsWith("ModuShop.Modules.", StringComparison.Ordinal)
                       && name.EndsWith(".Application", StringComparison.Ordinal);
            })
            .Distinct()
            .DefaultIfEmpty(typeof(Modules.Inventory.Application.Commands.ReserveStock.ReserveStockCommand).Assembly)
            .ToArray();
    }
}
