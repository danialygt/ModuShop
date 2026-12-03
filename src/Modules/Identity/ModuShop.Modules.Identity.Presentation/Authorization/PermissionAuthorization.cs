namespace ModuShop.Modules.Identity.Presentation.Authorization;

// Authorization policies are registered in Infrastructure (AuthorizationExtensions).
// This file kept as a marker for presentation-layer policy usage documentation.
public static class PermissionPolicyNames
{
    public const string Prefix = "perm:";
    public static string For(string permission) => Prefix + permission;
}
