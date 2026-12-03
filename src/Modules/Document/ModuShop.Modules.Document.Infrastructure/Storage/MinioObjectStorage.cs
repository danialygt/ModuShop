using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Minio;
using Minio.DataModel.Args;
using ModuShop.Modules.Document.Application.Abstractions;

namespace ModuShop.Modules.Document.Infrastructure.Storage;

/// <summary>
/// MinIO-backed object storage. Falls back to throwing clear errors when the server is unreachable —
/// local development can switch to LocalFileObjectStorage via configuration.
/// </summary>
public sealed class MinioObjectStorage : IObjectStorage
{
    private readonly IMinioClient _client;
    private readonly string _bucket;
    private readonly ILogger<MinioObjectStorage> _logger;

    public MinioObjectStorage(IConfiguration configuration, ILogger<MinioObjectStorage> logger)
    {
        _logger = logger;
        var endpoint = configuration["Minio:Endpoint"] ?? "localhost:9000";
        var accessKey = configuration["Minio:AccessKey"] ?? "minioadmin";
        var secretKey = configuration["Minio:SecretKey"] ?? "minioadmin";
        var useSsl = bool.TryParse(configuration["Minio:UseSsl"], out var ssl) && ssl;
        _bucket = configuration["Minio:Bucket"] ?? "modushop-documents";

        _client = new MinioClient()
            .WithEndpoint(endpoint)
            .WithCredentials(accessKey, secretKey)
            .WithSSL(useSsl)
            .Build();
    }

    public async Task<string> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        await EnsureBucketAsync(cancellationToken);

        var key = $"{DateTime.UtcNow:yyyy/MM/dd}/{Guid.NewGuid():N}-{fileName}";
        var put = new PutObjectArgs()
            .WithBucket(_bucket)
            .WithObject(key)
            .WithStreamData(content)
            .WithObjectSize(content.CanSeek ? content.Length : -1)
            .WithContentType(contentType);

        await _client.PutObjectAsync(put, cancellationToken);
        return key;
    }

    public async Task<Stream> DownloadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var ms = new MemoryStream();
        var args = new GetObjectArgs()
            .WithBucket(_bucket)
            .WithObject(storageKey)
            .WithCallbackStream(stream => stream.CopyTo(ms));

        await _client.GetObjectAsync(args, cancellationToken);
        ms.Position = 0;
        return ms;
    }

    public async Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var args = new RemoveObjectArgs()
            .WithBucket(_bucket)
            .WithObject(storageKey);
        await _client.RemoveObjectAsync(args, cancellationToken);
    }

    private async Task EnsureBucketAsync(CancellationToken cancellationToken)
    {
        try
        {
            var exists = await _client.BucketExistsAsync(
                new BucketExistsArgs().WithBucket(_bucket),
                cancellationToken);
            if (!exists)
            {
                await _client.MakeBucketAsync(
                    new MakeBucketArgs().WithBucket(_bucket),
                    cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "MinIO bucket check failed for {Bucket}", _bucket);
            throw;
        }
    }
}
