
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.Modules.Catalog.Application.Abstractions;
using ModuShop.Modules.Catalog.Application.Queries.GetProduct;
using ModuShop.Modules.Catalog.Domain.Entities;
using ModuShop.Modules.Catalog.Domain.Enums;

namespace ModuShop.Modules.Catalog.Infrastructure.Persistence;

public sealed class ProductRepository : IProductRepository
{
    private readonly CatalogDbContext _db;

    public ProductRepository(CatalogDbContext db) => _db = db;

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Products
            .Include(x => x.Variants)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
        => await _db.Products.AddAsync(product, cancellationToken);
}

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly CatalogDbContext _db;

    public CategoryRepository(CatalogDbContext db) => _db = db;

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Categories.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
        => await _db.Categories.AddAsync(category, cancellationToken);
}

public sealed class CatalogUnitOfWork : ICatalogUnitOfWork
{
    private readonly CatalogDbContext _db;

    public CatalogUnitOfWork(CatalogDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);

    public Task AddIntegrationEventAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
        => _db.AddIntegrationEventAsync(integrationEvent, cancellationToken);
}

public sealed class CatalogReadStore : ICatalogReadStore
{
    private readonly CatalogDbContext _db;

    public CatalogReadStore(CatalogDbContext db) => _db = db;

    public async Task<ProductDto?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _db.Products.AsNoTracking()
            .Include(x => x.Variants)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (product is null)
            return null;

        return Map(product);
    }

    public async Task<IReadOnlyList<ProductDto>> SearchProductsAsync(string? search, CancellationToken cancellationToken = default)
    {
        var query = _db.Products.AsNoTracking()
            .Include(x => x.Variants)
            .Include(x => x.Images)
            .Where(x => x.Status == ProductStatus.Published);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.Name.ToLower().Contains(term) ||
                (x.Description != null && x.Description.ToLower().Contains(term)));
        }

        var products = await query.OrderBy(x => x.Name).Take(50).ToListAsync(cancellationToken);
        return products.Select(Map).ToList();
    }

    private static ProductDto Map(Product product) => new(
        product.Id,
        product.Name,
        product.Description,
        product.SellerId,
        product.CategoryId,
        product.Status.ToString(),
        product.CreatedAtUtc,
        product.PublishedAtUtc,
        product.Variants.Select(v => new ProductVariantDto(v.Id, v.Sku, v.Name, v.IsActive)).ToList(),
        product.Images.Select(i => new ProductImageDto(i.Id, i.Url, i.AltText, i.SortOrder, i.IsPrimary)).ToList());
}
