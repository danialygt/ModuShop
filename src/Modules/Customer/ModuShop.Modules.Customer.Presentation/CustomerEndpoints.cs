using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.Modules.Customer.Application.Commands.AddCustomerAddress;
using ModuShop.Modules.Customer.Application.Commands.CreateCustomer;
using ModuShop.Modules.Customer.Application.Queries.GetCustomer;

namespace ModuShop.Modules.Customer.Presentation;

public static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customer").WithTags("Customer");

        group.MapPost("/", async (CreateCustomerCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/customer/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapPost("/{id:guid}/addresses", async (Guid id, AddAddressRequest body, ISender sender) =>
        {
            var result = await sender.Send(new AddCustomerAddressCommand(
                id,
                body.Title,
                body.Line1,
                body.City,
                body.PostalCode,
                body.MakeDefault));
            return result.IsSuccess
                ? Results.Created($"/api/customer/{id}/addresses/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetCustomerQuery(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.ErrorCode, message = result.ErrorMessage });
        });

        return app;
    }

    public sealed record AddAddressRequest(
        string Title,
        string Line1,
        string City,
        string PostalCode,
        bool MakeDefault = false);
}
