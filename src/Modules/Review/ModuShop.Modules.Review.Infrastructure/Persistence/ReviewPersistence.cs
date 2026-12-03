using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Review.Application.Abstractions;
using ModuShop.Modules.Review.Application.Queries.GetReview;
using ModuShop.Modules.Review.Domain.Entities;
using ModuShop.Modules.Review.Infrastructure.Persistence;

namespace ModuShop.Modules.Review.Infrastructure.Persistence;

public sealed class ReviewRepository : IReviewRepository
{
    private readonly ReviewDbContext _db;

    public ReviewRepository(ReviewDbContext db) => _db = db;

    public Task<ReviewRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(ReviewRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class ReviewUnitOfWork : IReviewUnitOfWork
{
    private readonly ReviewDbContext _db;

    public ReviewUnitOfWork(ReviewDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class ReviewReadStore : IReviewReadStore
{
    private readonly ReviewDbContext _db;

    public ReviewReadStore(ReviewDbContext db) => _db = db;

    public async Task<ReviewDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ReviewDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
