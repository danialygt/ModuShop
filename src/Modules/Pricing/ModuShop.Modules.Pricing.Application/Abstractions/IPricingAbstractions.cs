
using ModuShop.Modules.Pricing.Application.Queries.GetProductPrice;
using ModuShop.Modules.Pricing.Domain.Entities;

namespace ModuShop.Modules.Pricing.Application.Abstractions;

public interface IProductPriceRepository
{
    Task<ProductPrice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProductPrice?> GetCurrentByProductIdAsync(Guid productId, DateTime utcNow, CancellationToken cancellationToken = default);
    Task AddAsync(ProductPrice productPrice, CancellationToken cancellationToken = default);
}

public interface IPricingUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IPricingReadStore
{
    Task<ProductPriceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PriceHistoryDto>> GetHistoryAsync(Guid productId, CancellationToken cancellationToken = default);
}
