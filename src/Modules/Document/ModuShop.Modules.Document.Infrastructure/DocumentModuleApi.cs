using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Document.Application.Abstractions;
using ModuShop.Modules.Document.Domain.Entities;
using ModuShop.Modules.Document.Infrastructure.Persistence;

namespace ModuShop.Modules.Document.Infrastructure;

public sealed class DocumentModuleApi : IDocumentModuleApi
{
    private readonly DocumentDbContext _db;
    private readonly IObjectStorage _storage;

    public DocumentModuleApi(DocumentDbContext db, IObjectStorage storage)
    {
        _db = db;
        _storage = storage;
    }

    public async Task<Result<Guid>> RegisterAsync(
        string fileName,
        string contentType,
        string storageKey,
        long sizeBytes,
        string kind,
        Guid? ownerUserId = null,
        Guid? relatedEntityId = null,
        string? relatedEntityType = null,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.TryParse<DocumentKind>(kind, ignoreCase: true, out var documentKind))
            return Result.Failure<Guid>("document.kind_invalid", "Document kind is invalid.");

        try
        {
            var document = StoredDocument.Register(
                fileName,
                contentType,
                storageKey,
                sizeBytes,
                documentKind,
                ownerUserId,
                relatedEntityId,
                relatedEntityType);

            await _db.Documents.AddAsync(document, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success(document.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(ex.Code, ex.Message);
        }
    }

    public async Task<Result<Guid>> UploadAndRegisterAsync(
        Stream content,
        string fileName,
        string contentType,
        string kind,
        Guid? ownerUserId = null,
        Guid? relatedEntityId = null,
        string? relatedEntityType = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            long size = content.CanSeek ? content.Length : 0;
            var storageKey = await _storage.UploadAsync(content, fileName, contentType, cancellationToken);
            if (size <= 0)
                size = 1; // unknown stream length — metadata still needs a positive size

            return await RegisterAsync(
                fileName,
                contentType,
                storageKey,
                size,
                kind,
                ownerUserId,
                relatedEntityId,
                relatedEntityType,
                cancellationToken);
        }
        catch (Exception ex) when (ex is not DomainException)
        {
            return Result.Failure<Guid>("document.upload_failed", ex.Message);
        }
    }

    public async Task<Result> SoftDeleteAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        var document = await _db.Documents.FirstOrDefaultAsync(x => x.Id == documentId, cancellationToken);
        if (document is null)
            return Result.Failure("document.not_found", "Document was not found.");

        try
        {
            await _storage.DeleteAsync(document.StorageKey, cancellationToken);
        }
        catch
        {
            // Soft-delete metadata even if blob delete fails; operator can reconcile later.
        }

        document.SoftDelete();
        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
