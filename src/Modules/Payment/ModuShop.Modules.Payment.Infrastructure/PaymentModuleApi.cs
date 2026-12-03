using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;
using ModuShop.Modules.Payment.Application.Abstractions;
using ModuShop.Modules.Payment.Domain.Entities;

namespace ModuShop.Modules.Payment.Infrastructure;

public sealed class PaymentModuleApi : IPaymentModuleApi
{
    private readonly IPaymentRepository _repository;
    private readonly IPaymentUnitOfWork _unitOfWork;

    public PaymentModuleApi(IPaymentRepository repository, IPaymentUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> InitiateAsync(
        Guid orderId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
        if (existing is not null)
            return Result.Success(existing.Id);

        try
        {
            var payment = PaymentTransaction.Initiate(orderId, Money.Of(amount, currency), idempotencyKey);
            await _repository.AddAsync(payment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(payment.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }

    public async Task<Result> ConfirmCallbackAsync(
        Guid paymentId,
        string gatewayReference,
        string idempotencyKey,
        bool success,
        CancellationToken cancellationToken = default)
    {
        var payment = await _repository.GetByIdAsync(paymentId, cancellationToken);
        if (payment is null)
            return Result.Failure("payment.not_found", "Payment not found.");

        try
        {
            var changed = payment.ApplyCallback(success, gatewayReference, success ? null : "Gateway reported failure");
            if (!changed)
                return Result.Success();

            if (success)
            {
                await _unitOfWork.AddIntegrationEventAsync(
                    new PaymentSucceededIntegrationEvent(
                        payment.Id,
                        payment.OrderId,
                        payment.Amount.Amount,
                        payment.Amount.Currency,
                        gatewayReference),
                    cancellationToken);
            }
            else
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

    public async Task<Result<Guid>> InitiateRefundAsync(
        Guid orderId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
        if (existing is not null)
            return Result.Success(existing.Id);

        try
        {
            // Simulated gateway refund payout (Succeeded = money returned to customer).
            var refund = PaymentTransaction.Initiate(orderId, Money.Of(amount, currency), idempotencyKey);
            refund.ApplyCallback(true, $"sim-refund-{Guid.NewGuid():N}");
            await _repository.AddAsync(refund, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(refund.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
