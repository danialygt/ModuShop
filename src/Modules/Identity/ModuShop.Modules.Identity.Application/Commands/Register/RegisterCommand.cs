using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Identity.Application.Abstractions;
using ModuShop.Modules.Identity.Application.Auth;
using ModuShop.Modules.Identity.Domain.Authorization;

namespace ModuShop.Modules.Identity.Application.Commands.Register;

public sealed record RegisterCommand(
    string Email,
    string Password,
    string DisplayName,
    string Role = AppRoles.Customer) : ICommand<AuthTokenResponse>;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Role)
            .Must(r => AppRoles.All.Contains(r))
            .WithMessage("Role must be one of: Customer, Seller, Admin, Support.");
    }
}

public sealed class RegisterCommandHandler : ICommandHandler<RegisterCommand, AuthTokenResponse>
{
    private readonly IIdentityUserService _users;
    private readonly IRefreshTokenService _tokens;

    public RegisterCommandHandler(IIdentityUserService users, IRefreshTokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public async Task<Result<AuthTokenResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var (succeeded, userId, errors) = await _users.RegisterAsync(
            request.Email,
            request.Password,
            request.DisplayName,
            request.Role,
            cancellationToken);

        if (!succeeded || userId is null)
            return Result.Failure<AuthTokenResponse>("identity.register_failed", string.Join("; ", errors));

        var tokens = await _tokens.IssueTokensAsync(
            userId.Value,
            request.Email.Trim(),
            [request.Role],
            cancellationToken);

        return Result.Success(tokens);
    }
}
