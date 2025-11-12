using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Shared.Core;
using Shard.Takam.Sisini.Api.Services.Interfaces;
namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class SystemService : ISystemService
{
    private readonly SectorSpecification _sectorSpecification;
    private readonly IEnumerable<SystemDto> _univers;
    public SystemService(SectorSpecification sectorSpecification)
    {
        _sectorSpecification = sectorSpecification ?? throw new ArgumentNullException(nameof(sectorSpecification));
        _univers = GetAllSystems();
    }
    
    public IEnumerable<SystemDto> GetAllSystems()
    {
        return _sectorSpecification?.Systems?.Select(ConvertToSystemDto) ?? new List<SystemDto>();
    }
    
    public IEnumerable<SystemDto> GetUnivers()
    {
        return _univers;
    }
    
    public IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName)
    {
        var system = _univers.FirstOrDefault(s => s.Name == systemName);
    
        if (system == null)
            throw new KeyNotFoundException($"System '{systemName}' not found");

        return system.Planets;
    }
    public SystemDto? GetSystemByName(string systemName)
    {
        var system = _univers.FirstOrDefault(s => s.Name == systemName); // peut-être prendre mieux en charge les exeptions
        return system; 
    }
    public PlanetDto? GetPlanetByName(string systemName, string planetName)
    {
        var system = _univers.FirstOrDefault(s => s.Name == systemName);
        
        if (system == null)
            return null; 

        var planet = system.Planets.FirstOrDefault(p => p.Name == planetName);
    
        return planet; 
    }
    
    public SystemDto ConvertToSystemDto(SystemSpecification system)
    {
        if (system == null) throw new ArgumentNullException(nameof(system));

        return new SystemDto(system.Name, ConvertToPlanetDtos(system.Planets));
    }
    private List<PlanetDto> ConvertToPlanetDtos(IEnumerable<PlanetSpecification> planets)
    {
        return planets?.Select(planet => new PlanetDto(planet.Name, planet.Size)).ToList() ?? new List<PlanetDto>();
    }
}


