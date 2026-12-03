
using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Payment.Application.Abstractions;
using ModuShop.Modules.Payment.Domain.Entities;

namespace ModuShop.Modules.Payment.Application.Commands.InitiatePayment;

public sealed record InitiatePaymentCommand(
    Guid OrderId,
    decimal Amount,
    string Currency,
    string IdempotencyKey) : ICommand<Guid>;

public sealed class InitiatePaymentCommandValidator : AbstractValidator<InitiatePaymentCommand>
{
    public InitiatePaymentCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(3);
        RuleFor(x => x.IdempotencyKey).NotEmpty().MaximumLength(100);
    }
}

public sealed class InitiatePaymentCommandHandler : ICommandHandler<InitiatePaymentCommand, Guid>
{
    private readonly IPaymentRepository _repository;
    private readonly IPaymentUnitOfWork _unitOfWork;
    private readonly IPaymentGateway _gateway;

    public InitiatePaymentCommandHandler(
        IPaymentRepository repository,
        IPaymentUnitOfWork unitOfWork,
        IPaymentGateway gateway)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _gateway = gateway;
    }

    public async Task<Result<Guid>> Handle(InitiatePaymentCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdempotencyKeyAsync(request.IdempotencyKey, cancellationToken);
        if (existing is not null)
            return Result.Success(existing.Id);

        try
        {
            var payment = PaymentTransaction.Initiate(
                request.OrderId,
                Money.Of(request.Amount, request.Currency),
                request.IdempotencyKey);

            await _repository.AddAsync(payment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _gateway.ChargeAsync(
                payment.Id,
                payment.OrderId,
                payment.Amount.Amount,
                payment.Amount.Currency,
                cancellationToken);
            return Result.Success(payment.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
