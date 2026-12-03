using Microsoft.Extensions.Configuration;
using ModuShop.Modules.Document.Application.Abstractions;

namespace ModuShop.Modules.Document.Infrastructure.Storage;

/// <summary>
/// Dev/fallback object storage that writes under a local folder (no MinIO required).
/// </summary>
public sealed class LocalFileObjectStorage : IObjectStorage
{
    private readonly string _root;

    public LocalFileObjectStorage(IConfiguration configuration)
    {
        _root = configuration["DocumentStorage:LocalRoot"]
                ?? Path.Combine(Path.GetTempPath(), "modushop-documents");
        Directory.CreateDirectory(_root);
    }

    public async Task<string> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        _ = contentType;
        var key = $"{DateTime.UtcNow:yyyy/MM/dd}/{Guid.NewGuid():N}-{Sanitize(fileName)}";
        var fullPath = Path.Combine(_root, key.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, cancellationToken);
        return key;
    }

    public Task<Stream> DownloadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_root, storageKey.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("Object not found.", storageKey);

        Stream stream = File.OpenRead(fullPath);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_root, storageKey.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath))
            File.Delete(fullPath);
        return Task.CompletedTask;
    }

    private static string Sanitize(string fileName)
        => string.Join("_", fileName.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
}
