using ModuShop.Modules.Audit.Application.Queries.GetAudit;
using ModuShop.Modules.Audit.Domain.Entities;

namespace ModuShop.Modules.Audit.Application.Abstractions;

public interface IAuditRepository
{
    Task<AuditRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(AuditRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IAuditUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IAuditReadStore
{
    Task<AuditDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
