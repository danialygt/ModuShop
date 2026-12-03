using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.Modules.Return.Application.Commands.ApproveReturn;
using ModuShop.Modules.Return.Application.Commands.InitiateRefund;
using ModuShop.Modules.Return.Application.Commands.InspectReturn;
using ModuShop.Modules.Return.Application.Commands.RejectReturn;
using ModuShop.Modules.Return.Application.Commands.RequestReturn;
using ModuShop.Modules.Return.Application.Queries.GetReturn;

namespace ModuShop.Modules.Return.Presentation;

public static class ReturnEndpoints
{
    public static IEndpointRouteBuilder MapReturnEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/return").WithTags("Return");

        group.MapPost("/", async (RequestReturnCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/return/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        }).RequireAuthorization();

        group.MapPost("/{id:guid}/approve", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new ApproveReturnCommand(id));
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        }).RequireAuthorization("perm:returns.approve");

        group.MapPost("/{id:guid}/reject", async (Guid id, RejectBody body, ISender sender) =>
        {
            var result = await sender.Send(new RejectReturnCommand(id, body.Reason));
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        }).RequireAuthorization("perm:returns.approve");

        group.MapPost("/{id:guid}/inspect", async (Guid id, InspectBody body, ISender sender) =>
        {
            var result = await sender.Send(new InspectReturnCommand(id, body.Passed, body.Notes ?? string.Empty));
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        }).RequireAuthorization("perm:returns.inspect");

        group.MapPost("/{id:guid}/refund", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new InitiateRefundCommand(id));
            return result.IsSuccess
                ? Results.Ok(new { paymentId = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        }).RequireAuthorization("perm:returns.refund");

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetReturnQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.ErrorCode, message = result.ErrorMessage });
        }).RequireAuthorization();

        return app;
    }

    private sealed record RejectBody(string Reason);
    private sealed record InspectBody(bool Passed, string? Notes);
}
