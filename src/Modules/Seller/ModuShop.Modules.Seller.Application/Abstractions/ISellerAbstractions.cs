using ModuShop.Modules.Seller.Application.Queries.GetSeller;
using ModuShop.Modules.Seller.Domain.Entities;

namespace ModuShop.Modules.Seller.Application.Abstractions;

public interface ISellerRepository
{
    Task<SellerRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(SellerRoot aggregate, CancellationToken cancellationToken = default);
}

public interface ISellerUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ISellerReadStore
{
    Task<SellerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
