
using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Pricing.Application.Abstractions;
using ModuShop.Modules.Pricing.Application.Queries.GetProductPrice;
using ModuShop.Modules.Pricing.Domain.Entities;

namespace ModuShop.Modules.Pricing.Infrastructure.Persistence;

public sealed class ProductPriceRepository : IProductPriceRepository
{
    private readonly PricingDbContext _db;

    public ProductPriceRepository(PricingDbContext db) => _db = db;

    public Task<ProductPrice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.ProductPrices.Include(x => x.History).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<ProductPrice?> GetCurrentByProductIdAsync(Guid productId, DateTime utcNow, CancellationToken cancellationToken = default)
    {
        var candidates = await _db.ProductPrices
            .Include(x => x.History)
            .Where(x => x.ProductId == productId && x.ValidFromUtc <= utcNow)
            .OrderByDescending(x => x.ValidFromUtc)
            .ToListAsync(cancellationToken);

        return candidates.FirstOrDefault(x => x.IsEffectiveAt(utcNow));
    }

    public async Task AddAsync(ProductPrice productPrice, CancellationToken cancellationToken = default)
        => await _db.ProductPrices.AddAsync(productPrice, cancellationToken);
}

public sealed class PricingUnitOfWork : IPricingUnitOfWork
{
    private readonly PricingDbContext _db;

    public PricingUnitOfWork(PricingDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class PricingReadStore : IPricingReadStore
{
    private readonly PricingDbContext _db;

    public PricingReadStore(PricingDbContext db) => _db = db;

    public async Task<ProductPriceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var price = await _db.ProductPrices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return price is null
            ? null
            : new ProductPriceDto(price.Id, price.ProductId, price.Amount.Amount, price.Amount.Currency, price.ValidFromUtc, price.ValidToUtc);
    }

    public async Task<IReadOnlyList<PriceHistoryDto>> GetHistoryAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var prices = await _db.ProductPrices.AsNoTracking()
            .Include(x => x.History)
            .Where(x => x.ProductId == productId)
            .ToListAsync(cancellationToken);

        return prices.SelectMany(p => p.History)
            .OrderByDescending(h => h.RecordedAtUtc)
            .Select(h => new PriceHistoryDto(h.Id, h.Amount.Amount, h.Amount.Currency, h.ValidFromUtc, h.ValidToUtc, h.RecordedAtUtc))
            .ToList();
    }
}
