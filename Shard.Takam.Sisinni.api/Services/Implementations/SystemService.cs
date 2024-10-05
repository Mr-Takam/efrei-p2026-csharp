using Microsoft.Extensions.Caching.Memory;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class SystemService : ISystemService
{
    private readonly IResourceManagementService _resourceManagementService;
    private readonly ISystemManagementService _systemManagementService;
    private readonly ICacheService _cacheService;

    public SystemService(
        IResourceManagementService resourceManagementService, 
        ISystemManagementService systemManagementService,
        ICacheService cacheService)
    {
        _resourceManagementService = resourceManagementService ?? throw new ArgumentNullException(nameof(resourceManagementService));
        _systemManagementService = systemManagementService ?? throw new ArgumentNullException(nameof(systemManagementService));
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
    }

    public void ConsumePlanetResource(BuildingDto building, ref Dictionary<string, int> resourcesInventory)
    {
        var planet = _systemManagementService.GetPlanetByName(building.System, building.Planet);
        if (planet != null)
        {
            _resourceManagementService.ConsumePlanetResource(building, planet, ref resourcesInventory);
            UpdateUnivers(building, planet, resourcesInventory);
        }
    }

    private void UpdateUnivers(BuildingDto building, PlanetDto planet, Dictionary<string, int> resourcesInventory)
    {
        var univers = _cacheService.GetUniversFromCache().ToList();
        var systemIndex = univers.FindIndex(s => s.Name == building.System);
        var planetIndex = univers.ElementAt(systemIndex).Planets.ToList().FindIndex(p => p.Name == building.Planet);

        var selectedPlanet = univers[systemIndex].Planets[planetIndex];
        foreach (var resource in resourcesInventory)
        {
            if (selectedPlanet.ResourceQuantity.ContainsKey(resource.Key))
                selectedPlanet.ResourceQuantity[resource.Key] -= resource.Value;
        }

        _cacheService.UpdateUniversInCache(univers);
    }
}


