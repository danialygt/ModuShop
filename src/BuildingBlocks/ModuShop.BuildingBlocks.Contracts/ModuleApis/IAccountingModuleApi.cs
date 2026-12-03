using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface IAccountingModuleApi : IModuleApi
{
    Task<Result<Guid>> PostPaymentReceivedAsync(
        Guid paymentId,
        Guid orderId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> PostRefundAsync(
        Guid returnId,
        Guid orderId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken = default);
}
