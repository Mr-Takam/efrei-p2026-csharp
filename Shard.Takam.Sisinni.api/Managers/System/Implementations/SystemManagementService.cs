using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Implementations;

public class SystemManagementService : ISystemManagementService
{
    private readonly SectorSpecification _sectorSpecification;
    private readonly ICacheService _cacheService;

    public SystemManagementService(SectorSpecification sectorSpecification, ICacheService cacheService)
    {
        _sectorSpecification = sectorSpecification ?? throw new ArgumentNullException(nameof(sectorSpecification));
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
    }

    public IEnumerable<SystemDto> GetAllSystems()
    {
        return _sectorSpecification?.Systems?.Select(ConvertToSystemDto) ?? new List<SystemDto>();
    }

    public IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName)
    {
        var system = GetSystemByName(systemName);
        return system?.Planets ?? new List<PlanetDto>();
    }

    public SystemDto? GetSystemByName(string systemName)
    {
        var systems = GetAllSystems();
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

    private SystemDto ConvertToSystemDto(SystemSpecification system)
    {
        return new SystemDto(system.Name, ConvertToPlanetDtos(system.Planets));
    }

    private List<PlanetDto> ConvertToPlanetDtos(IEnumerable<PlanetSpecification> planets)
    {
        return planets?.Select(planet => new PlanetDto(planet.Name, planet.Size, planet.ResourceQuantity)).ToList() ?? new List<PlanetDto>();
    }
}
