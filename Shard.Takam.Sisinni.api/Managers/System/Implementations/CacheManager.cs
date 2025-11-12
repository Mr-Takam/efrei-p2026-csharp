using Microsoft.Extensions.Caching.Memory;
using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Implementations;

public class CacheManager : ICacheManager
{
    private readonly IMemoryCache _memoryCache;
    private readonly SectorSpecification _sectorSpecification;
    private const string UniversCacheKey = "UniversCacheKey";

    public CacheManager(IMemoryCache memoryCache, SectorSpecification sectorSpecification)
    {
        _memoryCache = memoryCache;
        _sectorSpecification = sectorSpecification ?? throw new ArgumentNullException(nameof(sectorSpecification));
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
        return _sectorSpecification?.Systems?.Select(system => new SystemDto(system.Name, ConvertToPlanetDtos(system.Planets))) ?? new List<SystemDto>();
    }
    
    private List<PlanetDto> ConvertToPlanetDtos(IEnumerable<PlanetSpecification> planets)
    {
        return planets?.Select(planet => new PlanetDto(planet.Name, planet.Size, planet.ResourceQuantity)).ToList() ?? new List<PlanetDto>();
    }
}
