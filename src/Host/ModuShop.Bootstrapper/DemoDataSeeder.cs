using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Catalog.Domain.Entities;
using ModuShop.Modules.Catalog.Infrastructure.Persistence;
using ModuShop.Modules.Inventory.Domain.Entities;
using ModuShop.Modules.Inventory.Infrastructure.Persistence;
using ModuShop.Modules.Pricing.Domain.Entities;
using ModuShop.Modules.Pricing.Infrastructure.Persistence;
using ModuShop.Modules.Promotion.Domain.Entities;
using ModuShop.Modules.Promotion.Infrastructure.Persistence;

namespace ModuShop.Bootstrapper;

public static class DemoDataSeeder
{
    public static async Task SeedDemoCatalogAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return;

        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DemoDataSeeder");

        try
        {
            var catalog = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
            var pricing = scope.ServiceProvider.GetRequiredService<PricingDbContext>();
            var inventory = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
            var promotions = scope.ServiceProvider.GetRequiredService<PromotionDbContext>();

            if (await catalog.Products.AnyAsync())
                return;

            var sellerA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var sellerB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

            var category = Category.Create("Electronics");
            await catalog.Categories.AddAsync(category);

            var phone = Product.Create("ModuPhone X", sellerA, category.Id, "Demo smartphone");
            phone.Publish();
            var caseCover = Product.Create("Soft Case", sellerB, category.Id, "Protective case");
            caseCover.Publish();
            await catalog.Products.AddRangeAsync(phone, caseCover);
            await catalog.SaveChangesAsync();

            await pricing.ProductPrices.AddAsync(ProductPrice.Create(phone.Id, Money.Of(12_000_000), DateTime.UtcNow.AddDays(-1)));
            await pricing.ProductPrices.AddAsync(ProductPrice.Create(caseCover.Id, Money.Of(350_000), DateTime.UtcNow.AddDays(-1)));
            await pricing.SaveChangesAsync();

            await inventory.StockItems.AddAsync(StockItem.Create(phone.Id, 10));
            await inventory.StockItems.AddAsync(StockItem.Create(caseCover.Id, 25));
            await inventory.SaveChangesAsync();

            await promotions.Roots.AddAsync(PromotionRoot.CreatePercentage("Spring", "SPRING10", 10));
            await promotions.SaveChangesAsync();

            logger.LogInformation("Seeded demo catalog/pricing/inventory/promotion data.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Demo catalog seed skipped (schemas or APIs may still be warming up).");
        }
    }
}
