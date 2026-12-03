using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.Reporting.Application.Abstractions;
using ModuShop.Modules.Reporting.Application.Queries.GetReporting;
using ModuShop.Modules.Reporting.Domain.Entities;
using ModuShop.Modules.Reporting.Infrastructure.Persistence;

namespace ModuShop.Modules.Reporting.Infrastructure.Persistence;

public sealed class ReportingRepository : IReportingRepository
{
    private readonly ReportingDbContext _db;

    public ReportingRepository(ReportingDbContext db) => _db = db;

    public Task<ReportingRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(ReportingRoot aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}

public sealed class ReportingUnitOfWork : IReportingUnitOfWork
{
    private readonly ReportingDbContext _db;

    public ReportingUnitOfWork(ReportingDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}

public sealed class ReportingReadStore : IReportingReadStore
{
    private readonly ReportingDbContext _db;

    public ReportingReadStore(ReportingDbContext db) => _db = db;

    public async Task<ReportingDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ReportingDto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
