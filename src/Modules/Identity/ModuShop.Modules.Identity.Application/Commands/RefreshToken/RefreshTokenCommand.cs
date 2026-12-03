using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Identity.Application.Abstractions;
using ModuShop.Modules.Identity.Application.Auth;

namespace ModuShop.Modules.Identity.Application.Commands.RefreshToken;

public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<AuthTokenResponse>;

public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public sealed class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, AuthTokenResponse>
{
    private readonly IRefreshTokenService _tokens;

    public RefreshTokenCommandHandler(IRefreshTokenService tokens) => _tokens = tokens;

    public async Task<Result<AuthTokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var rotated = await _tokens.RotateAsync(request.RefreshToken, cancellationToken);
        if (rotated is null)
            return Result.Failure<AuthTokenResponse>("identity.refresh_invalid", "Refresh token is invalid or expired.");

        return Result.Success(rotated);
    }
}
