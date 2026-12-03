using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.Modules.Payment.Application.Queries.GetPayment;
using ModuShop.Modules.Payment.Domain.Entities;

namespace ModuShop.Modules.Payment.Application.Abstractions;

public interface IPaymentRepository
{
    Task<PaymentTransaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PaymentTransaction?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);
    Task AddAsync(PaymentTransaction payment, CancellationToken cancellationToken = default);
}

public interface IPaymentUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task AddIntegrationEventAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}

public interface IPaymentReadStore
{
    Task<PaymentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IPaymentGateway
{
    Task<PaymentGatewayResult> ChargeAsync(
        Guid paymentId,
        Guid orderId,
        decimal amount,
        string currency,
        CancellationToken cancellationToken = default);
}

public sealed record PaymentGatewayResult(bool Success, string GatewayReference, string? FailureReason);
