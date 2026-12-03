using ModuShop.Modules.Identity.Application.Queries.GetIdentity;
using ModuShop.Modules.Identity.Domain.Entities;

namespace ModuShop.Modules.Identity.Application.Abstractions;

public interface IIdentityRepository
{
    Task<IdentityRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(IdentityRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IIdentityUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IIdentityReadStore
{
    Task<IdentityDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
