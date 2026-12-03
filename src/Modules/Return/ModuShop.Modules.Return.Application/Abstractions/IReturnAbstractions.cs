using ModuShop.Modules.Return.Application.Queries.GetReturn;
using ModuShop.Modules.Return.Domain.Entities;

namespace ModuShop.Modules.Return.Application.Abstractions;

public interface IReturnRepository
{
    Task<ReturnRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(ReturnRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IReturnUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IReturnReadStore
{
    Task<ReturnDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
