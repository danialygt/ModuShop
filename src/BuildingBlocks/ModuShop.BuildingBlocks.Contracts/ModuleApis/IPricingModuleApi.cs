using ModuShop.BuildingBlocks.Contracts.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface IPricingModuleApi : IModuleApi
{
    Task<PriceDto?> GetCurrentPriceAsync(Guid productId, CancellationToken cancellationToken = default);
}

public sealed record PriceDto(Guid ProductId, decimal Amount, string Currency, DateTime ValidFromUtc, DateTime? ValidToUtc);
