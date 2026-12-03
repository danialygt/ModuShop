using Microsoft.AspNetCore.Builder;
using ModuShop.Modules.Accounting.Presentation;
using ModuShop.Modules.Audit.Presentation;
using ModuShop.Modules.Cart.Presentation;
using ModuShop.Modules.Catalog.Presentation;
using ModuShop.Modules.Customer.Presentation;
using ModuShop.Modules.Document.Presentation;
using ModuShop.Modules.Identity.Presentation;
using ModuShop.Modules.Inventory.Presentation;
using ModuShop.Modules.Notification.Presentation;
using ModuShop.Modules.Order.Presentation;
using ModuShop.Modules.Payment.Presentation;
using ModuShop.Modules.Pricing.Presentation;
using ModuShop.Modules.Promotion.Presentation;
using ModuShop.Modules.Reporting.Presentation;
using ModuShop.Modules.Return.Presentation;
using ModuShop.Modules.Review.Presentation;
using ModuShop.Modules.Seller.Presentation;
using ModuShop.Modules.Shipping.Presentation;

namespace ModuShop.Bootstrapper;

public static class EndpointRegistration
{
    public static WebApplication MapModuShopEndpoints(this WebApplication app)
    {
        app.MapIdentityEndpoints();
        app.MapCustomerEndpoints();
        app.MapSellerEndpoints();
        app.MapCatalogEndpoints();
        app.MapPricingEndpoints();
        app.MapPromotionEndpoints();
        app.MapInventoryEndpoints();
        app.MapCartEndpoints();
        app.MapOrderEndpoints();
        app.MapPaymentEndpoints();
        app.MapShippingEndpoints();
        app.MapReviewEndpoints();
        app.MapReturnEndpoints();
        app.MapAccountingEndpoints();
        app.MapNotificationEndpoints();
        app.MapDocumentEndpoints();
        app.MapAuditEndpoints();
        app.MapReportingEndpoints();
        return app;
    }
}
