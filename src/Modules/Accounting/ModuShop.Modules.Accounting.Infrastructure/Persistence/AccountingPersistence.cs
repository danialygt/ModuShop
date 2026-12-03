using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Accounting.Application.Abstractions;
using ModuShop.Modules.Accounting.Application.Queries.GetAccounting;
using ModuShop.Modules.Accounting.Domain.Entities;
using ModuShop.Modules.Accounting.Infrastructure.Persistence;

namespace ModuShop.Modules.Accounting.Infrastructure.Persistence;

public sealed class AccountingRepository : IAccountingRepository
{
    private readonly AccountingDbContext _db;

    public AccountingRepository(AccountingDbContext db) => _db = db;

    public Task<AccountingRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(AccountingRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class AccountingUnitOfWork : IAccountingUnitOfWork
{
    private readonly AccountingDbContext _db;

    public AccountingUnitOfWork(AccountingDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class AccountingReadStore : IAccountingReadStore
{
    private readonly AccountingDbContext _db;

    public AccountingReadStore(AccountingDbContext db) => _db = db;

    public async Task<AccountingDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new AccountingDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
