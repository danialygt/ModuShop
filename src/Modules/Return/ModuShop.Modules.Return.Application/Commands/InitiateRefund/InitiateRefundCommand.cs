using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Return.Application.Abstractions;
using ModuShop.Modules.Return.Application.Sagas;

namespace ModuShop.Modules.Return.Application.Commands.InitiateRefund;

public sealed record InitiateRefundCommand(Guid ReturnId) : ICommand<Guid>;

public sealed class InitiateRefundCommandValidator : AbstractValidator<InitiateRefundCommand>
{
    public InitiateRefundCommandValidator() => RuleFor(x => x.ReturnId).NotEmpty();
}

public sealed class InitiateRefundCommandHandler : ICommandHandler<InitiateRefundCommand, Guid>
{
    private readonly IReturnRepository _repository;
    private readonly IReturnUnitOfWork _unitOfWork;
    private readonly IReturnProcessManager _processManager;
    private readonly IPaymentModuleApi _payments;

    public InitiateRefundCommandHandler(
        IReturnRepository repository,
        IReturnUnitOfWork unitOfWork,
        IReturnProcessManager processManager,
        IPaymentModuleApi payments)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _processManager = processManager;
        _payments = payments;
    }

    public async Task<Result<Guid>> Handle(InitiateRefundCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.ReturnId, cancellationToken);
        if (entity is null)
            return Result.Failure<Guid>("return.not_found", "Return not found.");

        // Refund is modeled as a payment initiation with negative semantics via idempotency key.
        var payment = await _payments.InitiateAsync(
            entity.OrderId,
            entity.RefundAmount.Amount,
            entity.RefundAmount.Currency,
            idempotencyKey: $"return-refund:{entity.Id:N}",
            cancellationToken);

        if (payment.IsFailure)
        {
            await _processManager.CompensateAsync(entity.Id, payment.ErrorMessage ?? "Refund initiation failed", cancellationToken);
            return Result.Failure<Guid>(payment.ErrorCode!, payment.ErrorMessage!);
        }

        try
        {
            entity.InitiateRefund(payment.Value);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _processManager.OnRefundInitiatedAsync(entity.Id, payment.Value, cancellationToken);
            entity.Complete();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(payment.Value);
        }
        catch (DomainException ex)
        {
            await _processManager.CompensateAsync(entity.Id, ex.Message, cancellationToken);
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
