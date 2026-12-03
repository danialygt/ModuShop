using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.Modules.Payment.Application.Commands.InitiatePayment;
using ModuShop.Modules.Payment.Application.Queries.GetPayment;

namespace ModuShop.Modules.Payment.Presentation;

public static class PaymentEndpoints
{
    public static IEndpointRouteBuilder MapPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/payment").WithTags("Payment");

        group.MapPost("/", async (InitiatePaymentCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/payment/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetPaymentQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/{id:guid}/callback", async (Guid id, PaymentCallbackRequest body, IPaymentModuleApi api) =>
        {
            var result = await api.ConfirmCallbackAsync(id, body.GatewayReference, body.IdempotencyKey, body.Success);
            return result.IsSuccess
                ? Results.NoContent()
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }

    private sealed record PaymentCallbackRequest(string GatewayReference, string IdempotencyKey, bool Success);
}
