using ModuShop.Modules.Promotion.Application.Queries.GetPromotion;
using ModuShop.Modules.Promotion.Domain.Entities;

namespace ModuShop.Modules.Promotion.Application.Abstractions;

public interface IPromotionRepository
{
    Task<PromotionRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(PromotionRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IPromotionUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IPromotionReadStore
{
    Task<PromotionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
