using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Interfaces;

public interface ISystemManagementService
{
    IEnumerable<SystemDto> GetAllSystems();
    SystemDto GetSystemByName(string systemName);
    IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName);
    PlanetDto? GetPlanetByName(string systemName, string planetName);
}