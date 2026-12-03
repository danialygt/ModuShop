using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;

namespace ModuShop.Modules.Notification.Presentation;

public static class NotificationEndpoints
{
    public static IEndpointRouteBuilder MapNotificationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/notification").WithTags("Notification");

        group.MapPost("/", async (EnqueueNotificationRequest request, INotificationModuleApi api) =>
        {
            var result = await api.EnqueueAsync(request.UserId, request.Channel, request.TemplateKey, request.PayloadJson);
            return result.IsSuccess
                ? Results.Created($"/api/notification/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }

    public sealed record EnqueueNotificationRequest(Guid UserId, string Channel, string TemplateKey, string PayloadJson);
}
