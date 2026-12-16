using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal class EntityCache<TDto>
{
    private readonly IMemoryCache _memoryCache;
    private readonly TimeSpan _expiration;
    private readonly ILogger<EntityCache<TDto>> _logger;
    private long _version;

    public EntityCache(IMemoryCache memoryCache, IOptions<CacheOptions> options, ILogger<EntityCache<TDto>> logger)
    {
        _memoryCache = memoryCache;
        _expiration = TimeSpan.FromSeconds(options.Value.ExpirationSeconds);
        _logger = logger;
    }

    public TValue GetOrAdd<TValue>(string key, Func<TValue> load)
    {
        var versionedKey = (typeof(TDto), Interlocked.Read(ref _version), key);
        if (_memoryCache.TryGetValue(versionedKey, out TValue cached))
        {
            return cached;
        }

        _logger.LogDebug("Cache miss for {EntityType} {CacheKey}", typeof(TDto).Name, key);
        return _memoryCache.Set(versionedKey, load(), _expiration);
    }

    public void Invalidate()
    {
        Interlocked.Increment(ref _version);
    }
}
