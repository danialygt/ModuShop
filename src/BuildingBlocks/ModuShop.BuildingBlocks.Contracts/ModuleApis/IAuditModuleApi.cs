using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface IAuditModuleApi : IModuleApi
{
    Task<Result<Guid>> RecordAsync(
        string eventType,
        string aggregateType,
        Guid aggregateId,
        string payloadJson,
        Guid? actorUserId = null,
        CancellationToken cancellationToken = default);
}
