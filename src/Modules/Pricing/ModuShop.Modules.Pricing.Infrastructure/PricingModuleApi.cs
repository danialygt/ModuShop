
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.Modules.Pricing.Application.Abstractions;

namespace ModuShop.Modules.Pricing.Infrastructure;

public sealed class PricingModuleApi : IPricingModuleApi
{
    private readonly IProductPriceRepository _repository;

    public PricingModuleApi(IProductPriceRepository repository) => _repository = repository;

    public async Task<PriceDto?> GetCurrentPriceAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var price = await _repository.GetCurrentByProductIdAsync(productId, DateTime.UtcNow, cancellationToken);
        return price is null
            ? null
            : new PriceDto(price.ProductId, price.Amount.Amount, price.Amount.Currency, price.ValidFromUtc, price.ValidToUtc);
    }
}
