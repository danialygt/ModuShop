using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;

namespace ModuShop.Modules.Accounting.Presentation;

public static class AccountingEndpoints
{
    public static IEndpointRouteBuilder MapAccountingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/accounting").WithTags("Accounting");

        group.MapPost("/payments", async (PostPaymentRequest request, IAccountingModuleApi api) =>
        {
            var result = await api.PostPaymentReceivedAsync(
                request.PaymentId,
                request.OrderId,
                request.Amount,
                request.Currency,
                request.IdempotencyKey);
            return result.IsSuccess
                ? Results.Created($"/api/accounting/journals/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }

    public sealed record PostPaymentRequest(Guid PaymentId, Guid OrderId, decimal Amount, string Currency, string IdempotencyKey);
}
