using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Interfaces;

public interface IResourceManager
{
    void ExtractResources(BuildingDto building, ref Dictionary<string, int> resourcesInventory);
}