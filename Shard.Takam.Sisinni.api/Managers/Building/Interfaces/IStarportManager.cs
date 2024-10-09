using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Building.Interfaces;

public interface IStarportManager
{
    UnitDto AddUnitToStarportQueue(string userId, BuildingDto starport, string unitType);
}