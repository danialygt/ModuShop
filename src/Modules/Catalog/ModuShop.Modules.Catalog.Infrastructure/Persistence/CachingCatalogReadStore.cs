using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using ModuShop.Modules.Catalog.Application.Abstractions;
using ModuShop.Modules.Catalog.Application.Queries.GetProduct;

namespace ModuShop.Modules.Catalog.Infrastructure.Persistence;

/// <summary>
/// Optional cache around catalog reads. Uses IMemoryCache always; Redis distributed cache when enabled.
/// </summary>
public sealed class CachingCatalogReadStore : ICatalogReadStore
{
    private readonly CatalogReadStore _inner;
    private readonly IMemoryCache _memory;
    private readonly IDistributedCache? _distributed;
    private readonly bool _useDistributed;
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(2);

    public CachingCatalogReadStore(
        CatalogReadStore inner,
        IMemoryCache memory,
        IConfiguration configuration,
        IDistributedCache? distributed = null)
    {
        _inner = inner;
        _memory = memory;
        _distributed = distributed;
        _useDistributed = configuration.GetValue("Redis:Enabled", false) && distributed is not null;
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var key = $"catalog:product:{id:N}";
        if (_memory.TryGetValue(key, out ProductDto? cached))
            return cached;

        if (_useDistributed && _distributed is not null)
        {
            var bytes = await _distributed.GetAsync(key, cancellationToken);
            if (bytes is { Length: > 0 })
            {
                cached = JsonSerializer.Deserialize<ProductDto>(bytes);
                if (cached is not null)
                {
                    _memory.Set(key, cached, Ttl);
                    return cached;
                }
            }
        }

        var product = await _inner.GetProductByIdAsync(id, cancellationToken);
        if (product is null)
            return null;

        _memory.Set(key, product, Ttl);
        if (_useDistributed && _distributed is not null)
        {
            var payload = JsonSerializer.SerializeToUtf8Bytes(product);
            await _distributed.SetAsync(
                key,
                payload,
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = Ttl },
                cancellationToken);
        }

        return product;
    }

    public Task<IReadOnlyList<ProductDto>> SearchProductsAsync(string? search, CancellationToken cancellationToken = default)
        => _inner.SearchProductsAsync(search, cancellationToken);
}
