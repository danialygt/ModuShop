using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;

namespace ModuShop.Modules.Shipping.Presentation;

public static class ShippingEndpoints
{
    public static IEndpointRouteBuilder MapShippingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/shipping").WithTags("Shipping");

        group.MapPost("/", async (CreateShipmentRequest request, IShippingModuleApi api) =>
        {
            var result = await api.CreateShipmentAsync(request.OrderId, request.SellerId, request.OrderItemIds);
            return result.IsSuccess
                ? Results.Created($"/api/shipping/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }

    public sealed record CreateShipmentRequest(Guid OrderId, Guid SellerId, IReadOnlyList<Guid> OrderItemIds);
}
