using Shard.Takam.Sisinni.Api.Models.Dtos;
using System.Collections.Generic;

namespace Shard.Takam.Sisinni.Api.Services.Interfaces;

public interface ISystemService
{
    void ConsumePlanetResource(BuildingDto building, ref Dictionary<string, int> resourcesConsumed);
    IEnumerable<SystemDto> GetUniversFromCache();
}