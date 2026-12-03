
using ModuShop.Modules.Catalog.Application.Queries.GetProduct;
using ModuShop.Modules.Catalog.Domain.Entities;

namespace ModuShop.Modules.Catalog.Application.Abstractions;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
}

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Category category, CancellationToken cancellationToken = default);
}

public interface ICatalogUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task AddIntegrationEventAsync(ModuShop.BuildingBlocks.Contracts.IntegrationEvents.IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}

public interface ICatalogReadStore
{
    Task<ProductDto?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductDto>> SearchProductsAsync(string? search, CancellationToken cancellationToken = default);
}
