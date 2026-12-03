namespace ModuShop.Modules.Document.Application.Abstractions;

/// <summary>
/// Binary object storage boundary. SQL only stores metadata (StorageKey).
/// </summary>
public interface IObjectStorage
{
    Task<string> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);

    Task<Stream> DownloadAsync(string storageKey, CancellationToken cancellationToken = default);

    Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default);
}
