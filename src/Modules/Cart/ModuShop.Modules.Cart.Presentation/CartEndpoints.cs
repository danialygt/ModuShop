
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.Modules.Cart.Application.Commands.AddCartItem;
using ModuShop.Modules.Cart.Application.Commands.CreateCart;
using ModuShop.Modules.Cart.Application.Queries.GetCart;

namespace ModuShop.Modules.Cart.Presentation;

public static class CartEndpoints
{
    public static IEndpointRouteBuilder MapCartEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cart").WithTags("Cart");

        group.MapPost("/", async (CreateCartCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/cart/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetCartQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/{id:guid}/items", async (Guid id, AddCartItemRequest body, ISender sender) =>
        {
            var result = await sender.Send(new AddCartItemCommand(
                id,
                body.ProductId,
                body.SellerId,
                body.ProductName,
                body.Quantity,
                body.UnitPrice,
                body.Currency));

            return result.IsSuccess
                ? Results.NoContent()
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }

    private sealed record AddCartItemRequest(
        Guid ProductId,
        Guid SellerId,
        string ProductName,
        int Quantity,
        decimal UnitPrice,
        string Currency);
}
