using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Shared.Core;
using Shard.Takam.Sisini.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Implementations
{
    public class SystemService : ISystemService
    {
        private readonly SectorSpecification sectorSpecification;

        public SystemService(SectorSpecification sectorSpecification)
        {
            this.sectorSpecification = sectorSpecification ?? throw new ArgumentNullException(nameof(sectorSpecification));
        }

        public IEnumerable<SystemDto> GetAllSystems()
        {
            return sectorSpecification.Systems.Select(system => new SystemDto
            {
                Name = system.Name,
                Planets = system.Planets?.Select(planet => new PlanetDto
                {
                    Name = planet.Name,
                    Size = planet.Size
                }).ToList() ?? new List<PlanetDto>()
            });
        }

        public SystemDto GetSystemByName(string systemName)
        {
            // Ajoutez une vérification de nullité ici
            if (sectorSpecification?.Systems == null)
            {
                return null;
            }

            var system = sectorSpecification.Systems.FirstOrDefault(s => s.Name.Equals(systemName, StringComparison.OrdinalIgnoreCase));

            // Vérifiez également si 'system' ou 'system.Planets' est null
            if (system == null)
            {
                return null;
            }

            return new SystemDto
            {
                Name = system.Name,
                Planets = system.Planets?.Select(planet => new PlanetDto
                {
                    Name = planet.Name,
                    Size = planet.Size
                }).ToList() ?? new List<PlanetDto>()
            };
        }

        public IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName)
        {
            var system = GetSystemByName(systemName);
            return system?.Planets;
        }

        public PlanetDto GetPlanetByName(string systemName, string planetName)
        {
            var system = GetSystemByName(systemName);
            return system?.Planets.Find(planet => planet.Name.Equals(planetName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
