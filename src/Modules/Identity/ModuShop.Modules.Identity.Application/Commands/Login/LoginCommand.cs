using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Identity.Application.Abstractions;
using ModuShop.Modules.Identity.Application.Auth;

namespace ModuShop.Modules.Identity.Application.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : ICommand<AuthTokenResponse>;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, AuthTokenResponse>
{
    private readonly IIdentityUserService _users;
    private readonly IRefreshTokenService _tokens;

    public LoginCommandHandler(IIdentityUserService users, IRefreshTokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public async Task<Result<AuthTokenResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var result = await _users.ValidateCredentialsAsync(request.Email, request.Password, cancellationToken);
        if (!result.Succeeded || result.UserId is null)
            return Result.Failure<AuthTokenResponse>("identity.invalid_credentials", "Invalid email or password.");

        var tokens = await _tokens.IssueTokensAsync(
            result.UserId.Value,
            request.Email.Trim(),
            result.Roles,
            cancellationToken);

        return Result.Success(tokens);
    }
}
