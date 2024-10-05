using Microsoft.Extensions.Caching.Memory;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Implementations;

public class CacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private const string UniversCacheKey = "UniversCacheKey";

    public CacheService(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    public IEnumerable<SystemDto> GetUniversFromCache()
    {
        if (!_memoryCache.TryGetValue(UniversCacheKey, out IEnumerable<SystemDto> univers))
        {
            univers = LoadUnivers();

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
                SlidingExpiration = TimeSpan.FromMinutes(30)
            };

            _memoryCache.Set(UniversCacheKey, univers, cacheOptions);
        }
        return univers;
    }

    public void UpdateUniversInCache(IEnumerable<SystemDto> updatedUnivers)
    {
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
            SlidingExpiration = TimeSpan.FromMinutes(30)
        };
        _memoryCache.Set(UniversCacheKey, updatedUnivers, cacheOptions);
    }

    private IEnumerable<SystemDto> LoadUnivers()
    {
        // You would load univers from some data source or service here.
        return new List<SystemDto>();
    }
}
