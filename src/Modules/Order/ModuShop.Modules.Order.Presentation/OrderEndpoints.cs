using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.Modules.Order.Application.Commands.CancelOrder;
using ModuShop.Modules.Order.Application.Commands.ConfirmOrder;
using ModuShop.Modules.Order.Application.Commands.PlaceOrder;
using ModuShop.Modules.Order.Application.Commands.StartCheckout;

namespace ModuShop.Modules.Order.Presentation;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders").WithTags("Order");

        group.MapPost("/checkout", async (CheckoutRequest request, ISender sender) =>
        {
            var discount = request.DiscountCode ?? request.PromoCode;
            var result = await sender.Send(new StartCheckoutCommand(request.CartId, request.CustomerId, discount));
            return result.IsSuccess
                ? Results.Accepted($"/api/orders/{result.Value.OrderId}", new
                {
                    id = result.Value.OrderId,
                    sagaId = result.Value.SagaId,
                    paymentId = result.Value.PaymentId,
                    payableAmount = result.Value.PayableAmount,
                    currency = result.Value.Currency,
                    status = "AwaitingPayment"
                })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("/customer/{customerId:guid}", async (
            Guid customerId,
            ClaimsPrincipal user,
            IOrderModuleApi orders) =>
        {
            if (!OrderAuthorization.CanAccessCustomer(user, customerId))
                return Results.Forbid();

            var list = await orders.ListByCustomerAsync(customerId);
            return Results.Ok(list.Select(o => new
            {
                id = o.OrderId,
                status = o.Status,
                totalAmount = o.TotalAmount,
                currency = o.Currency,
                customerId = o.CustomerId
            }));
        }).RequireAuthorization();

        group.MapGet("/seller/{sellerId:guid}", async (
            Guid sellerId,
            ClaimsPrincipal user,
            IOrderModuleApi orders,
            ISellerModuleApi sellers) =>
        {
            if (!await OrderAuthorization.CanAccessSellerAsync(user, sellerId, sellers))
                return Results.Forbid();

            var list = await orders.ListBySellerAsync(sellerId);
            return Results.Ok(list.Select(o => new
            {
                id = o.OrderId,
                status = o.Status,
                totalAmount = o.TotalAmount,
                currency = o.Currency,
                customerId = o.CustomerId
            }));
        }).RequireAuthorization();

        group.MapPost("/place", async (PlaceOrderCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/orders/{result.Value}", new { id = result.Value })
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

        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, IOrderModuleApi orders) =>
        {
            var order = await orders.GetOrderAsync(id);
            if (order is null)
                return Results.NotFound(new { error = "order.not_found", message = "Order not found." });

            if (!OrderAuthorization.CanAccessCustomer(user, order.CustomerId) && !OrderAuthorization.IsAdminOrSupport(user))
                return Results.Forbid();

            return Results.Ok(order);
        }).RequireAuthorization();

        return app;
    }

    public sealed record CheckoutRequest(
        Guid CartId,
        Guid CustomerId,
        string? DiscountCode = null,
        string? PromoCode = null,
        string? ShippingAddress = null);

    private sealed record CancelOrderRequest(string? Reason);
}

/// <summary>Shared authorization helpers for order ownership isolation (educational ABAC/RBAC mix).</summary>
public static class OrderAuthorization
{
    public static bool IsAdminOrSupport(ClaimsPrincipal user)
        => user.IsInRole("Admin") || user.IsInRole("Support");

    public static bool CanAccessCustomer(ClaimsPrincipal user, Guid customerId)
    {
        if (IsAdminOrSupport(user))
            return true;
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(id, out var userId) && userId == customerId;
    }

    public static async Task<bool> CanAccessSellerAsync(
        ClaimsPrincipal user,
        Guid sellerId,
        ISellerModuleApi sellers,
        CancellationToken cancellationToken = default)
    {
        if (user.IsInRole("Admin"))
            return true;

        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(id, out var userId) || !user.IsInRole("Seller"))
            return false;

        return await sellers.IsOwnedByUserAsync(sellerId, userId, cancellationToken);
    }
}
