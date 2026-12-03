using ModuShop.Modules.Pricing.Application.Queries.GetPricing;
using ModuShop.Modules.Pricing.Domain.Entities;

namespace ModuShop.Modules.Pricing.Application.Abstractions;

public interface IPricingRepository
{
    Task<PricingRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(PricingRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IPricingUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IPricingReadStore
{
    Task<PricingDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
