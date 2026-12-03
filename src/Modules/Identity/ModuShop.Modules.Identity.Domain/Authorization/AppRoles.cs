namespace ModuShop.Modules.Identity.Domain.Authorization;

public static class AppRoles
{
    public const string Customer = "Customer";
    public const string Seller = "Seller";
    public const string Admin = "Admin";
    public const string Support = "Support";

    public static readonly IReadOnlyList<string> All =
    [
        Customer,
        Seller,
        Admin,
        Support
    ];
}
