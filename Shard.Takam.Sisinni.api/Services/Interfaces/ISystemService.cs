using Shard.Takam.Sisinni.Api.Models.Dtos;
using System.Collections.Generic;

namespace Shard.Takam.Sisini.Api.Services.Interfaces;

public interface ISystemService
{
    IEnumerable<SystemDto> GetAllSystems();
    SystemDto GetSystemByName(string systemName);
    IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName);
    PlanetDto GetPlanetByName(string systemName, string planetName);
    Dictionary<string, int>? GetResourcesByPlanetName(string systemName, string planetName);
    void ConsumePlanetResource(BuildingDto building, ref Dictionary<string, int> resourcesConsumed);
    IEnumerable<SystemDto> GetUniversFromCache();
}