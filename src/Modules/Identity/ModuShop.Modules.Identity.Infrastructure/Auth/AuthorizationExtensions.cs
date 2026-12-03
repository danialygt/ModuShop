using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.Modules.Identity.Application.Abstractions;
using ModuShop.Modules.Identity.Domain.Authorization;

namespace ModuShop.Modules.Identity.Infrastructure.Auth;

public static class AuthorizationExtensions
{
    public const string PermissionPolicyPrefix = "perm:";

    public static IServiceCollection AddModuShopAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            foreach (var permission in Permissions.RoleMap.Values.SelectMany(x => x).Distinct())
            {
                options.AddPolicy(PermissionPolicyPrefix + permission, policy =>
                    policy.Requirements.Add(new PermissionRequirement(permission)));
            }

            options.AddPolicy("AdminOnly", p => p.RequireRole(AppRoles.Admin));
            options.AddPolicy("SellerOrAdmin", p => p.RequireRole(AppRoles.Seller, AppRoles.Admin));
            options.AddPolicy("SupportOrAdmin", p => p.RequireRole(AppRoles.Support, AppRoles.Admin));
        });

        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddScoped<IResourceOwnershipService, ResourceOwnershipService>();

        return services;
    }
}

public sealed class PermissionRequirement : IAuthorizationRequirement
{
    public PermissionRequirement(string permission) => Permission = permission;
    public string Permission { get; }
}

public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var hasPermission = context.User.Claims.Any(c =>
            c.Type == "permission" &&
            string.Equals(c.Value, requirement.Permission, StringComparison.OrdinalIgnoreCase));

        if (hasPermission || context.User.IsInRole(AppRoles.Admin))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
