using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.Modules.Identity.Application.Commands.Login;
using ModuShop.Modules.Identity.Application.Commands.RefreshToken;
using ModuShop.Modules.Identity.Application.Commands.Register;

namespace ModuShop.Modules.Identity.Presentation;

public static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/identity").WithTags("Identity");

        group.MapPost("/register", async (RegisterCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });
        })
        .AllowAnonymous()
        .WithName("Register");

        group.MapPost("/login", async (LoginCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.Unauthorized();
        })
        .AllowAnonymous()
        .WithName("Login");

        group.MapPost("/refresh", async (RefreshTokenCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.Unauthorized();
        })
        .AllowAnonymous()
        .WithName("RefreshToken");

        group.MapGet("/me", (HttpContext http) =>
        {
            var user = http.User;
            if (user.Identity?.IsAuthenticated != true)
                return Results.Unauthorized();

            return Results.Ok(new
            {
                id = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                email = user.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
                roles = user.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToArray(),
                permissions = user.FindAll("permission").Select(c => c.Value).ToArray()
            });
        })
        .RequireAuthorization()
        .WithName("GetCurrentUser");

        return app;
    }
}
