using System.Text.Json;
using AI.TaskProcessingPlatform.Application.Interfaces.Caching;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;

namespace AI.TaskProcessingPlatform.Infrastructure.Cache;

public sealed class DistributedCacheService : ICacheService
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IDistributedCache _distributedCache;
    private readonly RedisOptions _redisOptions;

    public DistributedCacheService(
        IDistributedCache distributedCache,
        IOptions<RedisOptions> redisOptions)
    {
        _distributedCache = distributedCache;
        _redisOptions = redisOptions.Value;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var bytes = await _distributedCache.GetAsync(key, cancellationToken);
        if (bytes is null || bytes.Length == 0)
        {
            return default;
        }

        return JsonSerializer.Deserialize<T>(bytes, SerializerOptions);
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? ttl = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(value);

        var payload = JsonSerializer.SerializeToUtf8Bytes(value, SerializerOptions);
        var effectiveTtl = ttl ?? TimeSpan.FromMinutes(_redisOptions.DefaultTtlMinutes);

        var cacheEntryOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = effectiveTtl
        };

        await _distributedCache.SetAsync(key, payload, cacheEntryOptions, cancellationToken);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        await _distributedCache.RemoveAsync(key, cancellationToken);
    }
}
