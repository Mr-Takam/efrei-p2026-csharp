using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Implementations;

public class UniversManager : IUniversManager
{
    private readonly SectorSpecification _sectorSpecification;
    private List<SystemDto> _universList;

    public UniversManager(SectorSpecification sectorSpecification)
    {
        _sectorSpecification = sectorSpecification ?? throw new ArgumentNullException(nameof(sectorSpecification));
        _universList = LoadUnivers().ToList();
    }

    
    public IEnumerable<SystemDto> GetUniversList()
    {
        return _universList;
    }

    
    public void RefreshUnivers(IEnumerable<SystemDto> updatedUnivers)
    {
        _universList = updatedUnivers.ToList();
    }

    
    private IEnumerable<SystemDto> LoadUnivers()
    {
        return _sectorSpecification?.Systems?.Select(system => new SystemDto(system.Name, ConvertToPlanetDtos(system.Planets))) ?? new List<SystemDto>();
    }

    
    private List<PlanetDto> ConvertToPlanetDtos(IEnumerable<PlanetSpecification> planets)
    {
        return planets?.Select(planet => new PlanetDto(planet.Name, planet.Size, planet.ResourceQuantity)).ToList() ?? new List<PlanetDto>();
    }
}

