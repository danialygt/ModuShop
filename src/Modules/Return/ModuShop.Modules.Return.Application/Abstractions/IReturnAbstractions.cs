using ModuShop.Modules.Return.Application.Queries.GetReturn;
using ModuShop.Modules.Return.Domain.Entities;
using ModuShop.Modules.Return.Domain.Sagas;

namespace ModuShop.Modules.Return.Application.Abstractions;

public interface IReturnRepository
{
    Task<ReturnRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(ReturnRequest aggregate, CancellationToken cancellationToken = default);
}

public interface IReturnSagaRepository
{
    Task<ReturnSaga?> GetByReturnIdAsync(Guid returnId, CancellationToken cancellationToken = default);
    Task AddAsync(ReturnSaga saga, CancellationToken cancellationToken = default);
}

public interface IReturnUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task AddIntegrationEventAsync(ModuShop.BuildingBlocks.Contracts.IntegrationEvents.IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}

public interface IReturnReadStore
{
    Task<ReturnDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
