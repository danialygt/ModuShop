using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Audit.Domain.Entities;
using ModuShop.Modules.Audit.Infrastructure.Persistence;

namespace ModuShop.Modules.Audit.Infrastructure;

public sealed class AuditModuleApi : IAuditModuleApi
{
    private readonly AuditDbContext _db;

    public AuditModuleApi(AuditDbContext db) => _db = db;

    public async Task<Result<Guid>> RecordAsync(
        string eventType,
        string aggregateType,
        Guid aggregateId,
        string payloadJson,
        Guid? actorUserId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entry = AuditEntry.Record(eventType, aggregateType, aggregateId, payloadJson, actorUserId);
            await _db.Entries.AddAsync(entry, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success(entry.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }
}
