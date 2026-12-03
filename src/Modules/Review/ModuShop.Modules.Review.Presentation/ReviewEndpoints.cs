using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;

namespace ModuShop.Modules.Review.Presentation;

public static class ReviewEndpoints
{
    public static IEndpointRouteBuilder MapReviewEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reviews").WithTags("Review");

        group.MapPost("/", async (SubmitReviewRequest request, IReviewModuleApi api) =>
        {
            var result = await api.SubmitAsync(
                request.ProductId,
                request.CustomerId,
                request.Rating,
                request.Title,
                request.Body,
                request.OrderId);
            return result.IsSuccess
                ? Results.Created($"/api/reviews/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/{id:guid}/approve", async (Guid id, IReviewModuleApi api) =>
        {
            var result = await api.ApproveAsync(id);
            return result.IsSuccess
                ? Results.NoContent()
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }

    public sealed record SubmitReviewRequest(
        Guid ProductId,
        Guid CustomerId,
        int Rating,
        string Title,
        string Body,
        Guid? OrderId = null);
}
