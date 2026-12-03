using System.Security.Claims;
using ModuShop.Modules.Identity.Application.Abstractions;

namespace ModuShop.Modules.Identity.Presentation.Authorization;

/// <summary>
/// Endpoint-level helpers for resource ownership checks.
/// </summary>
public static class ResourceOwnershipHelpers
{
    public static bool CanAccessOwnedResource(
        this IResourceOwnershipService ownership,
        ClaimsPrincipal user,
        Guid ownerUserId)
        => ownership.CanAccessCustomerResource(user, ownerUserId);

    public static Guid? GetUserId(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(id, out var userId) ? userId : null;
    }
}
