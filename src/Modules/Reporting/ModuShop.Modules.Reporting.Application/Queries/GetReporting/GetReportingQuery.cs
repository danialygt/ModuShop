using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Reporting.Application.Abstractions;

namespace ModuShop.Modules.Reporting.Application.Queries.GetReporting;

public sealed record GetReportingQuery(Guid Id) : IQuery<ReportingDto>;

public sealed record ReportingDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetReportingQueryHandler : IQueryHandler<GetReportingQuery, ReportingDto>
{
    private readonly IReportingReadStore _readStore;

    public GetReportingQueryHandler(IReportingReadStore readStore) => _readStore = readStore;

    public async Task<Result<ReportingDto>> Handle(GetReportingQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<ReportingDto>("reporting.not_found", "Reporting not found.");
        return Result.Success(dto);
    }
}
