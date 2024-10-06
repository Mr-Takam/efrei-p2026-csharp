using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Interfaces;

public interface IResourceManager
{
    void ConsumePlanetResource(BuildingDto building, PlanetDto planet, ref Dictionary<string, int> resourcesInventory);
}