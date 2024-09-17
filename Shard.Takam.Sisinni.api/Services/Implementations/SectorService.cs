using Shard.Shared.Core;

namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class SectorService
{
    private readonly string _seed;

    public SectorService(string seed)
    {
        _seed = seed;
    }

    public SectorSpecification GenerateSector()
    {
        var mapGenerator = new MapGenerator(new MapGeneratorOptions
        {
            Seed = _seed
        });

        return mapGenerator.Generate();  
    }

    public SystemSpecification? GetSystem(SectorSpecification sector, string systemName)
    {
        return sector.Systems.FirstOrDefault(s => s.Name.Equals(systemName, StringComparison.OrdinalIgnoreCase));
    }

    public PlanetSpecification? GetPlanet(SystemSpecification system, string planetName)
    {
        return system.Planets.FirstOrDefault(p => p.Name.Equals(planetName, StringComparison.OrdinalIgnoreCase));
    }
}

