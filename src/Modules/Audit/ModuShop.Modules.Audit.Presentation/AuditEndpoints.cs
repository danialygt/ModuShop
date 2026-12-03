using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;

namespace ModuShop.Modules.Audit.Presentation;

public static class AuditEndpoints
{
    public static IEndpointRouteBuilder MapAuditEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/audit").WithTags("Audit");

        group.MapPost("/entries", async (RecordAuditRequest request, IAuditModuleApi api) =>
        {
            var result = await api.RecordAsync(
                request.EventType,
                request.AggregateType,
                request.AggregateId,
                request.PayloadJson,
                request.ActorUserId);
            return result.IsSuccess
                ? Results.Created($"/api/audit/entries/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }

    public sealed record RecordAuditRequest(
        string EventType,
        string AggregateType,
        Guid AggregateId,
        string PayloadJson,
        Guid? ActorUserId = null);
}
