
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.Modules.Pricing.Application.Commands.SetProductPrice;
using ModuShop.Modules.Pricing.Application.Queries.GetProductPrice;

namespace ModuShop.Modules.Pricing.Presentation;

public static class PricingEndpoints
{
    public static IEndpointRouteBuilder MapPricingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/pricing").WithTags("Pricing");

        group.MapPost("/prices", async (SetProductPriceCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/pricing/products/{command.ProductId}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("/products/{productId:guid}/current", async (Guid productId, ISender sender) =>
        {
            var result = await sender.Send(new GetProductPriceQuery(productId));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }
}
