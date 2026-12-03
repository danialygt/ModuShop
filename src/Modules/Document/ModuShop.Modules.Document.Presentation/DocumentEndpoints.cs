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

        group.MapPost("/upload", async (HttpRequest request, IDocumentModuleApi api) =>
        {
            if (!request.HasFormContentType)
                return Results.BadRequest(new { error = "document.form_required", message = "multipart/form-data expected." });

            var form = await request.ReadFormAsync();
            var file = form.Files.GetFile("file");
            if (file is null || file.Length == 0)
                return Results.BadRequest(new { error = "document.file_required", message = "file is required." });

            var kind = form["kind"].ToString();
            if (string.IsNullOrWhiteSpace(kind))
                kind = "Other";

            await using var stream = file.OpenReadStream();
            var result = await api.UploadAndRegisterAsync(
                stream,
                file.FileName,
                string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                kind);

            return result.IsSuccess
                ? Results.Created($"/api/documents/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        }).DisableAntiforgery();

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
