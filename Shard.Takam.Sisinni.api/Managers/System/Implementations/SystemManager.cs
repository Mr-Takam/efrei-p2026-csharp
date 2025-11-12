using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Implementations;

public class SystemManager : ISystemManager
{
    private readonly IUniversManager _universManager;

    public SystemManager(IUniversManager universManager)
    {
        _universManager = universManager;
    }

    public IEnumerable<SystemDto> GetAllSystems()
    {
        return _universManager.GetUniversList();
    }
    
    public void UpdateSystems(BuildingDto building, PlanetDto planet, Dictionary<string, int> resourcesInventory)
    {
        var univers = _universManager.GetUniversList().ToList();
        var systemIndex = univers.FindIndex(s => s.Name == building.System);
        var planetIndex = univers.ElementAt(systemIndex).Planets.ToList().FindIndex(p => p.Name == building.Planet);

        var selectedPlanet = univers[systemIndex].Planets[planetIndex];
        foreach (var resource in resourcesInventory)
        {
            if (selectedPlanet.ResourceQuantity.ContainsKey(resource.Key))
                selectedPlanet.ResourceQuantity[resource.Key] -= resource.Value;
        }
        _universManager.RefreshUnivers(univers);
    }
    
    public SystemDto SelectRandomSystem()
    {
        var allSystems = GetAllSystems().ToList();

        if (!allSystems.Any())
            throw new InvalidOperationException("No systems are available to assign to the user.");

        var randomIndex = Random.Shared.Next(allSystems.Count);
        var randomSystem = allSystems[randomIndex];

        return new SystemDto(randomSystem.Name, randomSystem.Planets);
    }

    public IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName)
    {
        var system = GetSystemByName(systemName);
        return system?.Planets ?? new List<PlanetDto>();
    }

    public SystemDto? GetSystemByName(string systemName)
    {
        var systems = _universManager.GetUniversList();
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
