using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Return.Application.Abstractions;
using ModuShop.Modules.Return.Application.Queries.GetReturn;
using ModuShop.Modules.Return.Domain.Entities;
using ModuShop.Modules.Return.Infrastructure.Persistence;

namespace ModuShop.Modules.Return.Infrastructure.Persistence;

public sealed class ReturnRepository : IReturnRepository
{
    private readonly ReturnDbContext _db;

    public ReturnRepository(ReturnDbContext db) => _db = db;

    public Task<ReturnRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(ReturnRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class ReturnUnitOfWork : IReturnUnitOfWork
{
    private readonly ReturnDbContext _db;

    public ReturnUnitOfWork(ReturnDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class ReturnReadStore : IReturnReadStore
{
    private readonly ReturnDbContext _db;

    public ReturnReadStore(ReturnDbContext db) => _db = db;

    public async Task<ReturnDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ReturnDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
