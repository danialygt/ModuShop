using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Document.Domain.Entities;
using ModuShop.Modules.Document.Infrastructure.Persistence;

namespace ModuShop.Modules.Document.Infrastructure;

public sealed class DocumentModuleApi : IDocumentModuleApi
{
    private readonly DocumentDbContext _db;

    public DocumentModuleApi(DocumentDbContext db) => _db = db;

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

    public async Task<Result> SoftDeleteAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        var document = await _db.Documents.FirstOrDefaultAsync(x => x.Id == documentId, cancellationToken);
        if (document is null)
            return Result.Failure("document.not_found", "Document was not found.");

        document.SoftDelete();
        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
