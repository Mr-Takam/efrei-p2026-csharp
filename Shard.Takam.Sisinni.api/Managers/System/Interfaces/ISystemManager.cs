using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Interfaces;

public interface ISystemManager
{
    IEnumerable<SystemDto> GetAllSystems();
    void UpdateSystems(BuildingDto building, PlanetDto planet, Dictionary<string, int> resourcesInventory);
    SystemDto SelectRandomSystem();
    SystemDto GetSystemByName(string systemName);
    IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName);
    PlanetDto? GetPlanetByName(string systemName, string planetName);
    Dictionary<string, int>? GetResourcesByPlanetName(string systemName, string planetName);
}