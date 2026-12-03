using ModuShop.Modules.Catalog.Application.Queries.GetCatalog;
using ModuShop.Modules.Catalog.Domain.Entities;

namespace ModuShop.Modules.Catalog.Application.Abstractions;

public interface ICatalogRepository
{
    Task<CatalogRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(CatalogRoot aggregate, CancellationToken cancellationToken = default);
}

public interface ICatalogUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ICatalogReadStore
{
    Task<CatalogDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
