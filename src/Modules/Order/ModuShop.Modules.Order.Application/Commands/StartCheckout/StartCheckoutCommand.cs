using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Order.Application.Checkout;

namespace ModuShop.Modules.Order.Application.Commands.StartCheckout;

public sealed record StartCheckoutCommand(Guid CartId, Guid CustomerId) : ICommand<CheckoutStartResult>;

public sealed class StartCheckoutCommandValidator : AbstractValidator<StartCheckoutCommand>
{
    public StartCheckoutCommandValidator()
    {
        RuleFor(x => x.CartId).NotEmpty();
        RuleFor(x => x.CustomerId).NotEmpty();
    }
}

public sealed class StartCheckoutCommandHandler : ICommandHandler<StartCheckoutCommand, CheckoutStartResult>
{
    private readonly ICheckoutProcessManager _processManager;

    public StartCheckoutCommandHandler(ICheckoutProcessManager processManager)
        => _processManager = processManager;

    public Task<Result<CheckoutStartResult>> Handle(StartCheckoutCommand request, CancellationToken cancellationToken)
        => _processManager.StartAsync(request.CartId, request.CustomerId, cancellationToken);
}
