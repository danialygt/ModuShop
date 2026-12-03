using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ModuShop.Modules.Identity.Application.Abstractions;
using ModuShop.Modules.Identity.Application.Auth;
using ModuShop.Modules.Identity.Domain.Authorization;
using ModuShop.Modules.Identity.Infrastructure.Identity;
using ModuShop.Modules.Identity.Infrastructure.Persistence;

namespace ModuShop.Modules.Identity.Infrastructure.Auth;

public sealed class IdentityUserService : IIdentityUserService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityUserService(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    public async Task<(Guid UserId, string Email, IReadOnlyList<string> Roles)?> FindByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null || !user.IsActive)
            return null;

        var roles = await _userManager.GetRolesAsync(user);
        return (user.Id, user.Email!, roles.ToList());
    }

    public async Task<(bool Succeeded, Guid? UserId, string[] Errors)> RegisterAsync(
        string email,
        string password,
        string displayName,
        string role,
        CancellationToken cancellationToken = default)
    {
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing is not null)
            return (false, null, ["Email is already registered."]);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = displayName.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            IsActive = true
        };

        var create = await _userManager.CreateAsync(user, password);
        if (!create.Succeeded)
            return (false, null, create.Errors.Select(e => e.Description).ToArray());

        var roleResult = await _userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
            return (false, null, roleResult.Errors.Select(e => e.Description).ToArray());

        return (true, user.Id, []);
    }

    public async Task<(bool Succeeded, Guid? UserId, IReadOnlyList<string> Roles)> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null || !user.IsActive)
            return (false, null, Array.Empty<string>());

        if (!await _userManager.CheckPasswordAsync(user, password))
            return (false, null, Array.Empty<string>());

        var roles = await _userManager.GetRolesAsync(user);
        return (true, user.Id, roles.ToList());
    }
}

public sealed class RefreshTokenService : IRefreshTokenService
{
    private readonly IdentityDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwt;
    private readonly JwtOptions _options;

    public RefreshTokenService(
        IdentityDbContext db,
        UserManager<ApplicationUser> userManager,
        IJwtTokenService jwt,
        IOptions<JwtOptions> options)
    {
        _db = db;
        _userManager = userManager;
        _jwt = jwt;
        _options = options.Value;
    }

    public async Task<AuthTokenResponse> IssueTokensAsync(
        Guid userId,
        string email,
        IEnumerable<string> roles,
        CancellationToken cancellationToken = default)
    {
        var roleList = roles.ToList();
        var permissions = roleList
            .SelectMany(r => Permissions.RoleMap.TryGetValue(r, out var perms) ? perms : [])
            .Distinct()
            .ToList();

        var (accessToken, accessExpires) = _jwt.CreateAccessToken(userId, email, roleList, permissions);
        var rawRefresh = GenerateRefreshToken();
        var refresh = new RefreshToken
        {
            UserId = userId,
            TokenHash = Hash(rawRefresh),
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_options.RefreshTokenDays)
        };

        _db.RefreshTokens.Add(refresh);
        await _db.SaveChangesAsync(cancellationToken);

        return new AuthTokenResponse(
            accessToken,
            accessExpires,
            rawRefresh,
            refresh.ExpiresAtUtc,
            userId,
            email,
            roleList);
    }

    public async Task<AuthTokenResponse?> RotateAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var hash = Hash(refreshToken);
        var existing = await _db.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.TokenHash == hash, cancellationToken);

        if (existing is null || !existing.IsActive || existing.User is null || !existing.User.IsActive)
            return null;

        existing.RevokedAtUtc = DateTime.UtcNow;

        var roles = await _userManager.GetRolesAsync(existing.User);
        var response = await IssueTokensAsync(existing.User.Id, existing.User.Email!, roles, cancellationToken);

        // Link rotation chain for audit / reuse detection.
        var newHash = Hash(response.RefreshToken);
        var newlyIssued = await _db.RefreshTokens.FirstAsync(x => x.TokenHash == newHash, cancellationToken);
        existing.ReplacedByTokenHash = newlyIssued.TokenHash;
        await _db.SaveChangesAsync(cancellationToken);

        return response;
    }

    private static string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }

    private static string Hash(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }
}
