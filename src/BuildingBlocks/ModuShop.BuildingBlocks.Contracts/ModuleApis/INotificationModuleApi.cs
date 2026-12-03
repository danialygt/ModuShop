using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface INotificationModuleApi : IModuleApi
{
    Task<Result<Guid>> EnqueueAsync(
        Guid userId,
        string channel,
        string templateKey,
        string payloadJson,
        CancellationToken cancellationToken = default);
}
