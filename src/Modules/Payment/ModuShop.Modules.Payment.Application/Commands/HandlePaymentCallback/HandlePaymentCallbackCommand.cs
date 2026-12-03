
using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Payment.Application.Abstractions;
using ModuShop.Modules.Payment.Domain.Enums;

namespace ModuShop.Modules.Payment.Application.Commands.HandlePaymentCallback;

public sealed record HandlePaymentCallbackCommand(
    Guid PaymentId,
    string GatewayReference,
    string IdempotencyKey,
    bool Success,
    string? FailureReason = null) : ICommand;

public sealed class HandlePaymentCallbackCommandValidator : AbstractValidator<HandlePaymentCallbackCommand>
{
    public HandlePaymentCallbackCommandValidator()
    {
        RuleFor(x => x.PaymentId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).NotEmpty().MaximumLength(100);
    }
}

public sealed class HandlePaymentCallbackCommandHandler : ICommandHandler<HandlePaymentCallbackCommand>
{
    private readonly IPaymentRepository _repository;
    private readonly IPaymentUnitOfWork _unitOfWork;

    public HandlePaymentCallbackCommandHandler(IPaymentRepository repository, IPaymentUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(HandlePaymentCallbackCommand request, CancellationToken cancellationToken)
    {
        var payment = await _repository.GetByIdAsync(request.PaymentId, cancellationToken);
        if (payment is null)
            return Result.Failure("payment.not_found", "Payment not found.");

        // Idempotency: reject mismatched keys; duplicate matching callbacks are no-ops.
        if (!string.Equals(payment.IdempotencyKey, request.IdempotencyKey, StringComparison.Ordinal))
            return Result.Failure("payment.idempotency_mismatch", "Idempotency key does not match payment.");

        try
        {
            var changed = payment.ApplyCallback(request.Success, request.GatewayReference, request.FailureReason);
            if (!changed)
                return Result.Success();

            if (payment.Status == PaymentStatus.Succeeded)
            {
                await _unitOfWork.AddIntegrationEventAsync(
                    new PaymentSucceededIntegrationEvent(
                        payment.Id,
                        payment.OrderId,
                        payment.Amount.Amount,
                        payment.Amount.Currency,
                        payment.GatewayReference!),
                    cancellationToken);
            }
            else if (payment.Status == PaymentStatus.Failed)
            {
                await _unitOfWork.AddIntegrationEventAsync(
                    new PaymentFailedIntegrationEvent(payment.Id, payment.OrderId, payment.FailureReason ?? "failed"),
                    cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Code, ex.Message);
        }
    }
}
