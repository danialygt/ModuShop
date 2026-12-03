
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.Modules.Inventory.Application.Commands.CreateStockItem;
using ModuShop.Modules.Inventory.Application.Commands.ReserveStock;
using ModuShop.Modules.Inventory.Application.Queries.GetStock;

namespace ModuShop.Modules.Inventory.Presentation;

public static class InventoryEndpoints
{
    public static IEndpointRouteBuilder MapInventoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/inventory").WithTags("Inventory");

        group.MapPost("/stock", async (CreateStockItemCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/inventory/stock/{command.ProductId}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("/stock/{productId:guid}", async (Guid productId, ISender sender) =>
        {
            var result = await sender.Send(new GetStockQuery(productId));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/reserve", async (ReserveStockCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Ok(new { reservationId = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }
}
