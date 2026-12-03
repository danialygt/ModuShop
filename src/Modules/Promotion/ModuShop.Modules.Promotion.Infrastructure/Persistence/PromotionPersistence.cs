using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Promotion.Application.Abstractions;
using ModuShop.Modules.Promotion.Application.Queries.GetPromotion;
using ModuShop.Modules.Promotion.Domain.Entities;
using ModuShop.Modules.Promotion.Infrastructure.Persistence;

namespace ModuShop.Modules.Promotion.Infrastructure.Persistence;

public sealed class PromotionRepository : IPromotionRepository
{
    private readonly PromotionDbContext _db;

    public PromotionRepository(PromotionDbContext db) => _db = db;

    public Task<PromotionRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(PromotionRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class PromotionUnitOfWork : IPromotionUnitOfWork
{
    private readonly PromotionDbContext _db;

    public PromotionUnitOfWork(PromotionDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class PromotionReadStore : IPromotionReadStore
{
    private readonly PromotionDbContext _db;

    public PromotionReadStore(PromotionDbContext db) => _db = db;

    public async Task<PromotionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new PromotionDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
