using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Implementations;

public class SystemManager : ISystemManager
{
    private readonly ICacheManager _cacheManager;

    public SystemManager(ICacheManager cacheManager)
    {
        _cacheManager = cacheManager ?? throw new ArgumentNullException(nameof(cacheManager));
    }

    public IEnumerable<SystemDto> GetAllSystems()
    {
        return _cacheManager.GetUniversFromCache();
    }

    public IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName)
    {
        var system = GetSystemByName(systemName);
        return system?.Planets ?? new List<PlanetDto>();
    }

    public SystemDto? GetSystemByName(string systemName)
    {
        var systems = _cacheManager.GetUniversFromCache();
        return systems.FirstOrDefault(s => s.Name == systemName);
    }

    public PlanetDto? GetPlanetByName(string systemName, string planetName)
    {
        var system = GetSystemByName(systemName);
        return system?.Planets.FirstOrDefault(p => p.Name == planetName);
    }

    public Dictionary<string, int>? GetResourcesByPlanetName(string systemName, string planetName)
    {
        var planet = GetPlanetByName(systemName, planetName);
        return planet?.ResourceQuantity;
    }
}
