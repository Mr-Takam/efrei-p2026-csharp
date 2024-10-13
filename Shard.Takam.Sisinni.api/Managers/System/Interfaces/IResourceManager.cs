using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Interfaces;

public interface IResourceManager
{
    Dictionary<string, int> ResourceInventoryHandler(UserDto user);
}