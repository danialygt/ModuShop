using ModuShop.Modules.Identity.Application.Auth;

namespace ModuShop.Modules.Identity.Application.Abstractions;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateAccessToken(Guid userId, string email, IEnumerable<string> roles, IEnumerable<string> permissions);
}

public interface IRefreshTokenService
{
    Task<AuthTokenResponse> IssueTokensAsync(Guid userId, string email, IEnumerable<string> roles, CancellationToken cancellationToken = default);
    Task<AuthTokenResponse?> RotateAsync(string refreshToken, CancellationToken cancellationToken = default);
}

public interface IIdentityUserService
{
    Task<(Guid UserId, string Email, IReadOnlyList<string> Roles)?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, Guid? UserId, string[] Errors)> RegisterAsync(string email, string password, string displayName, string role, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, Guid? UserId, IReadOnlyList<string> Roles)> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken = default);
}

public interface IResourceOwnershipService
{
    bool IsAdminOrSupport(System.Security.Claims.ClaimsPrincipal user);
    bool OwnsResource(System.Security.Claims.ClaimsPrincipal user, Guid ownerUserId);
    bool CanAccessCustomerResource(System.Security.Claims.ClaimsPrincipal user, Guid customerUserId);
}
