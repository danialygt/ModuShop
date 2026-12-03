using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Audit.Application.Abstractions;
using ModuShop.Modules.Audit.Application.Queries.GetAudit;
using ModuShop.Modules.Audit.Domain.Entities;
using ModuShop.Modules.Audit.Infrastructure.Persistence;

namespace ModuShop.Modules.Audit.Infrastructure.Persistence;

public sealed class AuditRepository : IAuditRepository
{
    private readonly AuditDbContext _db;

    public AuditRepository(AuditDbContext db) => _db = db;

    public Task<AuditRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(AuditRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class AuditUnitOfWork : IAuditUnitOfWork
{
    private readonly AuditDbContext _db;

    public AuditUnitOfWork(AuditDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class AuditReadStore : IAuditReadStore
{
    private readonly AuditDbContext _db;

    public AuditReadStore(AuditDbContext db) => _db = db;

    public async Task<AuditDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new AuditDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
