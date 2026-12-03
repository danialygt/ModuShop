using ModuShop.Modules.Reporting.Application.Queries.GetReporting;
using ModuShop.Modules.Reporting.Domain.Entities;

namespace ModuShop.Modules.Reporting.Application.Abstractions;

public interface IReportingRepository
{
    Task<ReportingRoot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(ReportingRoot aggregate, CancellationToken cancellationToken = default);
}

public interface IReportingUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IReportingReadStore
{
    Task<ReportingDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
