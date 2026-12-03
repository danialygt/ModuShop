using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.Modules.Order.Application.Commands.CancelOrder;
using ModuShop.Modules.Order.Application.Commands.ConfirmOrder;
using ModuShop.Modules.Order.Application.Commands.PlaceOrder;
using ModuShop.Modules.Order.Application.Commands.StartCheckout;
using ModuShop.Modules.Order.Application.Queries.GetOrder;

namespace ModuShop.Modules.Order.Presentation;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/order").WithTags("Order");

        group.MapPost("/checkout", async (StartCheckoutCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Accepted($"/api/order/{result.Value.OrderId}", result.Value)
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/place", async (PlaceOrderCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/order/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/{id:guid}/confirm", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new ConfirmOrderCommand(id));
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/{id:guid}/cancel", async (Guid id, CancelOrderRequest body, ISender sender) =>
        {
            var result = await sender.Send(new CancelOrderCommand(id, body.Reason ?? "Cancelled"));
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetOrderQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }

    private sealed record CancelOrderRequest(string? Reason);
}
