using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.Document.Domain.Events;

namespace ModuShop.Modules.Document.Domain.Entities;

public enum DocumentKind
{
    Invoice = 0,
    ShippingLabel = 1,
    ReturnForm = 2,
    Other = 3
}

/// <summary>
/// Metadata for a file stored in object storage (MinIO). Binary content stays outside SQL.
/// </summary>
public sealed class StoredDocument : AggregateRoot<Guid>
{
    private StoredDocument()
    {
    }

    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public string StorageKey { get; private set; } = string.Empty;
    public long SizeBytes { get; private set; }
    public DocumentKind Kind { get; private set; }
    public Guid? OwnerUserId { get; private set; }
    public Guid? RelatedEntityId { get; private set; }
    public string? RelatedEntityType { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public bool IsDeleted { get; private set; }

    public static StoredDocument Register(
        string fileName,
        string contentType,
        string storageKey,
        long sizeBytes,
        DocumentKind kind,
        Guid? ownerUserId = null,
        Guid? relatedEntityId = null,
        string? relatedEntityType = null)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new DomainException("document.file_name_required", "File name is required.");
        if (string.IsNullOrWhiteSpace(contentType))
            throw new DomainException("document.content_type_required", "Content type is required.");
        if (string.IsNullOrWhiteSpace(storageKey))
            throw new DomainException("document.storage_key_required", "Storage key is required.");
        if (sizeBytes <= 0)
            throw new DomainException("document.size_invalid", "Size must be positive.");

        var document = new StoredDocument
        {
            Id = Guid.NewGuid(),
            FileName = fileName.Trim(),
            ContentType = contentType.Trim(),
            StorageKey = storageKey.Trim(),
            SizeBytes = sizeBytes,
            Kind = kind,
            OwnerUserId = ownerUserId,
            RelatedEntityId = relatedEntityId,
            RelatedEntityType = string.IsNullOrWhiteSpace(relatedEntityType) ? null : relatedEntityType.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        document.RaiseDomainEvent(new DocumentRegisteredDomainEvent(document.Id, document.StorageKey, kind.ToString()));
        return document;
    }

    public void SoftDelete()
    {
        if (IsDeleted)
            return;
        IsDeleted = true;
        RaiseDomainEvent(new DocumentDeletedDomainEvent(Id, StorageKey));
    }
}
