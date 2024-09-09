using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Shared.Core;
using Shard.Takam.Sisini.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class SystemService : ISystemService
{
    private readonly SectorSpecification _sectorSpecification;

    public SystemService(SectorSpecification sectorSpecification)
    {
        this._sectorSpecification = sectorSpecification;
    }

    // Méthode auxiliaire pour transformer un objet planète en PlanetDto
    private List<PlanetDto> ConvertToPlanetDtos(IEnumerable<PlanetSpecification> planets)
    {
        return planets?.Select(planet => new PlanetDto
        {
            Name = planet.Name,
            Size = planet.Size
        }).ToList() ?? new List<PlanetDto>();
    }

    // Méthode auxiliaire pour transformer un objet système en SystemDto
    public SystemDto ConvertToSystemDto(SystemSpecification system)
    {
        return new SystemDto
        {
            Name = system.Name,
            Planets = ConvertToPlanetDtos(system.Planets)
        };
    }

    public IEnumerable<SystemDto> GetAllSystems()
    {
        return _sectorSpecification.Systems.Select(ConvertToSystemDto);
    }

    public SystemDto GetSystemByName(string systemName)
    {
        if (_sectorSpecification?.Systems == null)
        {
            return null;
        }

        var system = _sectorSpecification.Systems
            .FirstOrDefault(s => s.Name.Equals(systemName, StringComparison.OrdinalIgnoreCase));

        return system != null ? ConvertToSystemDto(system) : null;
    }

    public IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName)
    {
        var system = GetSystemByName(systemName);

        if (system == null) { return null; }

        return system?.Planets;
    }

    public PlanetDto GetPlanetByName(string systemName, string planetName)
    {
        var system = GetSystemByName(systemName);

        if (system == null) { return null; }

        return system?.Planets.Find(planet => planet.Name.Equals(planetName, StringComparison.OrdinalIgnoreCase));
    }
}
