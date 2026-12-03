using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface IPromotionModuleApi : IModuleApi
{
    Task<Result<PromotionQuoteDto>> QuoteAsync(
        string code,
        decimal orderTotal,
        string currency,
        CancellationToken cancellationToken = default);
}

public sealed record PromotionQuoteDto(
    Guid PromotionId,
    string Code,
    decimal DiscountAmount,
    decimal PayableAmount,
    string Currency);
