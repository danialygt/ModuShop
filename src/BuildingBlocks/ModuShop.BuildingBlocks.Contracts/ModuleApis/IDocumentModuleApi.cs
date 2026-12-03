using ModuShop.BuildingBlocks.Contracts.Abstractions;
using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.BuildingBlocks.Contracts.ModuleApis;

public interface IDocumentModuleApi : IModuleApi
{
    Task<Result<Guid>> RegisterAsync(
        string fileName,
        string contentType,
        string storageKey,
        long sizeBytes,
        string kind,
        Guid? ownerUserId = null,
        Guid? relatedEntityId = null,
        string? relatedEntityType = null,
        CancellationToken cancellationToken = default);

    Task<Result<Guid>> UploadAndRegisterAsync(
        Stream content,
        string fileName,
        string contentType,
        string kind,
        Guid? ownerUserId = null,
        Guid? relatedEntityId = null,
        string? relatedEntityType = null,
        CancellationToken cancellationToken = default);

    Task<Result> SoftDeleteAsync(Guid documentId, CancellationToken cancellationToken = default);
}
