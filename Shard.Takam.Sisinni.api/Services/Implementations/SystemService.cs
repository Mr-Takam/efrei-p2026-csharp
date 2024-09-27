using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Shared.Core;
using Shard.Takam.Sisini.Api.Services.Interfaces;
namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class SystemService : ISystemService
{
    private readonly SectorSpecification _sectorSpecification;
    private readonly Dictionary<string, Dictionary<string, PlanetDto>> _univers;

    public SystemService(SectorSpecification sectorSpecification)
    {
        _sectorSpecification = sectorSpecification ?? throw new ArgumentNullException(nameof(sectorSpecification));
        _univers = InitializeSystems();
    }
    
    public IEnumerable<SystemDto> GetAllSystems()
    {
        return _sectorSpecification?.Systems?.Select(ConvertToSystemDto) ?? new List<SystemDto>();
    }
    

    public IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName)
    {
        if (string.IsNullOrEmpty(systemName))
            throw new ArgumentException("System name cannot be null or empty", nameof(systemName));

        _univers.TryGetValue(systemName, out var planetDict);
        return planetDict.Values.ToList();
    }
     
    
    public SystemDto? GetSystemByName(string systemName)
    {
        if (string.IsNullOrEmpty(systemName))
            throw new ArgumentException("System name cannot be null or empty", nameof(systemName));

        if (_univers.TryGetValue(systemName, out var planetDict))
            return new SystemDto(systemName, planetDict.Values.ToList());
        
        return null; // System not found
    }
    public PlanetDto? GetPlanetByName(string systemName, string planetName)
    {
        if (string.IsNullOrEmpty(systemName))
            throw new ArgumentException("System or Planet name cannot be null or empty", nameof(systemName));

        if (_univers.TryGetValue(systemName, out var planetDict))
        {
            if (planetDict.TryGetValue(planetName, out var planetDto))
            {
                return planetDto;
            }
        }

        return null; // Planet or system not found
    }
    public Dictionary<string, int>? GetResourcesByPlanetName(string systemName, string planetName)
            {
                var planet = GetPlanetByName(systemName, planetName);
                return planet.ResourceQuantity;
            }
    
    
    public SystemDto ConvertToSystemDto(SystemSpecification system)
    {
        if (system == null) throw new ArgumentNullException(nameof(system));

        return new SystemDto(system.Name, ConvertToPlanetDtos(system.Planets));
    }
    private List<PlanetDto> ConvertToPlanetDtos(IEnumerable<PlanetSpecification> planets)
    {
        return planets?.Select(planet => new PlanetDto(planet.Name, planet.Size, planet.ResourceQuantity)).ToList() ?? new List<PlanetDto>();
    }
    
        
    private Dictionary<string, Dictionary<string, PlanetDto>> InitializeSystems()
    {
        var univers = new Dictionary<string, Dictionary<string, PlanetDto>>();

        foreach (var system in _sectorSpecification?.Systems ?? new List<SystemSpecification>())
        {
            var planetDtos = ConvertToPlanetDtos(system.Planets);
            var planetDict = planetDtos.ToDictionary(planet => planet.Name);
            univers[system.Name] = planetDict;
        }
        return univers;
    }

    public Dictionary<string, Dictionary<string, PlanetDto>> Univers => _univers;
}

