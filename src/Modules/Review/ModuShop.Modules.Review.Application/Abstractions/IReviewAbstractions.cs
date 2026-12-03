using ModuShop.Modules.Review.Application.Queries.GetReview;
using ModuShop.Modules.Review.Domain.Entities;

namespace ModuShop.Modules.Review.Application.Abstractions;

public interface IReviewRepository
{
    Task<ReviewRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(ReviewRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IReviewUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IReviewReadStore
{
    Task<ReviewDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
