using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Audit.Application.Abstractions;

namespace ModuShop.Modules.Audit.Application.Queries.GetAudit;

public sealed record GetAuditQuery(Guid Id) : IQuery<AuditDto>;

public sealed record AuditDto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class GetAuditQueryHandler : IQueryHandler<GetAuditQuery, AuditDto>
{
    private readonly IAuditReadStore _readStore;

    public GetAuditQueryHandler(IAuditReadStore readStore) => _readStore = readStore;

    public async Task<Result<AuditDto>> Handle(GetAuditQuery request, CancellationToken cancellationToken)
    {
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<AuditDto>("audit.not_found", "Audit not found.");
        return Result.Success(dto);
    }
}
