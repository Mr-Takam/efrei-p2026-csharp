using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Models;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Building.Interfaces;

public interface IBuildingManager
{
    BuildingDto? CreateBuilding(CreateBuildingRequest request, UserDto user, IClock clock);
    BuildingDto? GetBuilding(UserDto user, string buildingId, IUnitManager unitManager);
}