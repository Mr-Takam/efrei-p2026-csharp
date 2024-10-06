using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.Building.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.Api.Managers.Building.Implementations;

public class BuildingManager : IBuildingManager
{
    
    public BuildingDto? CreateBuilding(CreateBuildingRequest request, UserDto user, IClock clock)
    {
        var builder = user.Units.FirstOrDefault(u => u.Id == request.BuilderId && u.Type == "builder");
        if (builder == null) return null;

        return new BuildingDto(
            Guid.NewGuid().ToString(),
            request.Type,
            request.ResourceCategory,
            builder.System,
            builder.Planet,
            clock.Now.AddMinutes(5),
            clock
        );
    }

    public BuildingDto? GetBuilding(UserDto user, string buildingId, IUnitManager unitManager)
    {
        var building = user?.Buildings?.FirstOrDefault(b => b.Id == buildingId);
        if (building == null || unitManager.UnitIsMoving(user)) return null;

        if (building.IsBuilt)
        {
            building.EstimatedBuildTime = null;
        }
        
        return building;
    }
}
