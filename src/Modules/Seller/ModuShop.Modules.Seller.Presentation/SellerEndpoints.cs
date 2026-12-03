using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.Modules.Seller.Application.Abstractions;
using ModuShop.Modules.Seller.Application.Commands.CreateSeller;
using ModuShop.Modules.Seller.Application.Queries.GetSeller;
using ModuShop.Modules.Seller.Domain.Entities;

namespace ModuShop.Modules.Seller.Presentation;

public static class SellerEndpoints
{
    public static IEndpointRouteBuilder MapSellerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/seller").WithTags("Seller");

        group.MapPost("/", async (CreateSellerCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/seller/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/{id:guid}/approve", async (Guid id, ISellerRepository repository, ISellerUnitOfWork unitOfWork) =>
        {
            var seller = await repository.GetByIdAsync(id);
            if (seller is null)
                return Results.NotFound();

            try
            {
                seller.Approve();
                await unitOfWork.SaveChangesAsync();
                return Results.Ok(new { id, status = seller.Status.ToString() });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetSellerQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }
}
