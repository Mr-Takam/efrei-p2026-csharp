using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Interfaces;

public interface IUniversManager
{
    IEnumerable<SystemDto> GetUniversList();
    void RefreshUnivers(IEnumerable<SystemDto> updatedUnivers);
}