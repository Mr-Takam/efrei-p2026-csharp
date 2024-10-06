using Microsoft.Extensions.Caching.Memory;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class SystemService : ISystemService
{
    private readonly IResourceManager _resourceManager;
    private readonly ISystemManager _systemManager;
    private readonly ICacheManager _cacheManager;

    public SystemService(
        IResourceManager resourceManager, 
        ISystemManager systemManager,
        ICacheManager cacheManager)
    {
        _resourceManager = resourceManager ?? throw new ArgumentNullException(nameof(resourceManager));
        _systemManager = systemManager ?? throw new ArgumentNullException(nameof(systemManager));
        _cacheManager = cacheManager ?? throw new ArgumentNullException(nameof(cacheManager));
    }

    public void ConsumePlanetResource(BuildingDto building, ref Dictionary<string, int> resourcesInventory)
    {
        var planet = _systemManager.GetPlanetByName(building.System, building.Planet);
        if (planet != null)
        {
            _resourceManager.ConsumePlanetResource(building, planet, ref resourcesInventory);
            UpdateUnivers(building, planet, resourcesInventory);
        }
    }

    private void UpdateUnivers(BuildingDto building, PlanetDto planet, Dictionary<string, int> resourcesInventory)
    {
        var univers = _cacheManager.GetUniversFromCache().ToList();
        var systemIndex = univers.FindIndex(s => s.Name == building.System);
        var planetIndex = univers.ElementAt(systemIndex).Planets.ToList().FindIndex(p => p.Name == building.Planet);

        var selectedPlanet = univers[systemIndex].Planets[planetIndex];
        foreach (var resource in resourcesInventory)
        {
            if (selectedPlanet.ResourceQuantity.ContainsKey(resource.Key))
                selectedPlanet.ResourceQuantity[resource.Key] -= resource.Value;
        }

        _cacheManager.UpdateUniversInCache(univers);
    }
}


