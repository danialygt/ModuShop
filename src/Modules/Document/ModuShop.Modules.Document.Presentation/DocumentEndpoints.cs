using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;

namespace ModuShop.Modules.Document.Presentation;

public static class DocumentEndpoints
{
    public static IEndpointRouteBuilder MapDocumentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/documents").WithTags("Document");

        group.MapPost("/", async (RegisterDocumentRequest request, IDocumentModuleApi api) =>
        {
            var result = await api.RegisterAsync(
                request.FileName,
                request.ContentType,
                request.StorageKey,
                request.SizeBytes,
                request.Kind,
                request.OwnerUserId,
                request.RelatedEntityId,
                request.RelatedEntityType);
            return result.IsSuccess
                ? Results.Created($"/api/documents/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapDelete("/{id:guid}", async (Guid id, IDocumentModuleApi api) =>
        {
            var result = await api.SoftDeleteAsync(id);
            return result.IsSuccess
                ? Results.NoContent()
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }

    public sealed record RegisterDocumentRequest(
        string FileName,
        string ContentType,
        string StorageKey,
        long SizeBytes,
        string Kind,
        Guid? OwnerUserId = null,
        Guid? RelatedEntityId = null,
        string? RelatedEntityType = null);
}
