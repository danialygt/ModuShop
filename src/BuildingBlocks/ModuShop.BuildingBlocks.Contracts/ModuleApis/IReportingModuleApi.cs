using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface IReportingModuleApi : IModuleApi
{
    Task<Result> ApplyPaymentSucceededAsync(
        Guid paymentId,
        Guid orderId,
        decimal amount,
        string currency,
        DateTime occurredAtUtc,
        CancellationToken cancellationToken = default);

    Task<Result<DailySalesDto?>> GetDailySalesAsync(
        DateOnly dayUtc,
        string currency,
        CancellationToken cancellationToken = default);
}

public sealed record DailySalesDto(DateOnly DayUtc, string Currency, int PaidOrderCount, decimal GrossAmount);
