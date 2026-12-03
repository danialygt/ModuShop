namespace ModuShop.Modules.Identity.Application.Auth;

public sealed record AuthTokenResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc,
    Guid UserId,
    string Email,
    IReadOnlyList<string> Roles);

public sealed record JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "ModuShop";
    public string Audience { get; set; } = "ModuShop";
    public string Key { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 14;
}
