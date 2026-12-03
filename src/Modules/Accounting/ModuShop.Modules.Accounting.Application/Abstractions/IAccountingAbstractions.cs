using ModuShop.Modules.Accounting.Application.Queries.GetAccounting;
using ModuShop.Modules.Accounting.Domain.Entities;

namespace ModuShop.Modules.Accounting.Application.Abstractions;

public interface IAccountingRepository
{
    Task<AccountingRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(AccountingRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IAccountingUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IAccountingReadStore
{
    Task<AccountingDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
