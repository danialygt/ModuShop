
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.Modules.Catalog.Application.Commands.AddProductVariant;
using ModuShop.Modules.Catalog.Application.Commands.CreateCategory;
using ModuShop.Modules.Catalog.Application.Commands.CreateProduct;
using ModuShop.Modules.Catalog.Application.Commands.PublishProduct;
using ModuShop.Modules.Catalog.Application.Queries.GetProduct;
using ModuShop.Modules.Catalog.Application.Queries.SearchProducts;

namespace ModuShop.Modules.Catalog.Presentation;

public static class CatalogEndpoints
{
    public static IEndpointRouteBuilder MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/catalog").WithTags("Catalog");

        group.MapPost("/products", async (CreateProductCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/catalog/products/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("/products", async (string? search, ISender sender) =>
        {
            var result = await sender.Send(new SearchProductsQuery(search));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("/products/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetProductQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/products/{id:guid}/publish", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new PublishProductCommand(id));
            return result.IsSuccess
                ? Results.NoContent()
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/products/{id:guid}/variants", async (Guid id, AddVariantRequest body, ISender sender) =>
        {
            var result = await sender.Send(new AddProductVariantCommand(id, body.Sku, body.Name));
            return result.IsSuccess
                ? Results.Created($"/api/catalog/products/{id}/variants/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/categories", async (CreateCategoryCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/catalog/categories/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }

    private sealed record AddVariantRequest(string Sku, string Name);
}
