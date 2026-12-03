using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.IntegrationEvents;
using ModuShop.Modules.Return.Application.Abstractions;
using ModuShop.Modules.Return.Application.Queries.GetReturn;
using ModuShop.Modules.Return.Domain.Entities;
using ModuShop.Modules.Return.Domain.Sagas;

namespace ModuShop.Modules.Return.Infrastructure.Persistence;

public sealed class ReturnRepository : IReturnRepository
{
    private readonly ReturnDbContext _db;

    public ReturnRepository(ReturnDbContext db) => _db = db;

    public Task<ReturnRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Returns.Include(x => x.Lines).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(ReturnRequest aggregate, CancellationToken cancellationToken = default)
        => await _db.Returns.AddAsync(aggregate, cancellationToken);
}

public sealed class ReturnSagaRepository : IReturnSagaRepository
{
    private readonly ReturnDbContext _db;

    public ReturnSagaRepository(ReturnDbContext db) => _db = db;

    public Task<ReturnSaga?> GetByReturnIdAsync(Guid returnId, CancellationToken cancellationToken = default)
        => _db.ReturnSagas.FirstOrDefaultAsync(x => x.ReturnId == returnId, cancellationToken);

    public async Task AddAsync(ReturnSaga saga, CancellationToken cancellationToken = default)
        => await _db.ReturnSagas.AddAsync(saga, cancellationToken);
}

public sealed class ReturnUnitOfWork : IReturnUnitOfWork
{
    private readonly ReturnDbContext _db;

    public ReturnUnitOfWork(ReturnDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);

    public Task AddIntegrationEventAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
        => _db.AddIntegrationEventAsync(integrationEvent, cancellationToken);
}

public sealed class ReturnReadStore : IReturnReadStore
{
    private readonly ReturnDbContext _db;

    public ReturnReadStore(ReturnDbContext db) => _db = db;

    public async Task<ReturnDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Returns.AsNoTracking()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
            return null;

        return new ReturnDto(
            entity.Id,
            entity.OrderId,
            entity.CustomerId,
            entity.Status.ToString(),
            entity.Reason,
            entity.RefundAmount.Amount,
            entity.RefundAmount.Currency,
            entity.CreatedAtUtc,
            entity.Lines.Select(l => new ReturnLineDto(l.ProductId, l.Quantity, l.UnitPrice.Amount, l.UnitPrice.Currency)).ToList());
    }
}
