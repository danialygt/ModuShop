using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface IPaymentModuleApi : IModuleApi
{
    Task<Result<Guid>> InitiateAsync(Guid orderId, decimal amount, string currency, string idempotencyKey, CancellationToken cancellationToken = default);
    Task<Result> ConfirmCallbackAsync(Guid paymentId, string gatewayReference, string idempotencyKey, bool success, CancellationToken cancellationToken = default);
    Task<Result<Guid>> InitiateRefundAsync(Guid orderId, decimal amount, string currency, string idempotencyKey, CancellationToken cancellationToken = default);
}
