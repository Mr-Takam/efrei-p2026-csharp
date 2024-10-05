using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Interfaces;

public interface ICacheService
{
    IEnumerable<SystemDto> GetUniversFromCache();
    void UpdateUniversInCache(IEnumerable<SystemDto> updatedUnivers);
}