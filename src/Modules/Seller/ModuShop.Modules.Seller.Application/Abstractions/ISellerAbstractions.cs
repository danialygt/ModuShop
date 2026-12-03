using ModuShop.Modules.Seller.Application.Queries.GetSeller;
using ModuShop.Modules.Seller.Domain.Entities;

namespace ModuShop.Modules.Seller.Application.Abstractions;

public interface ISellerRepository
{
    Task<SellerStore?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<SellerStore?> GetByOwnerUserIdAsync(Guid ownerUserId, CancellationToken cancellationToken = default);
    Task AddAsync(SellerStore aggregate, CancellationToken cancellationToken = default);
}

public interface ISellerUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ISellerReadStore
{
    Task<SellerDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
