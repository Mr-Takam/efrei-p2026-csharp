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
    private readonly IClock _clock;
// améliorer la gestion des erreur a la prochaine version pour le moment flemme
    public BuildingManager(IClock clock)
    {
        _clock = clock;
    }
    
    public BuildingDto? CreateBuilding(CreateBuildingRequest request, UserDto user)
    {
        var builder = user.Units.FirstOrDefault(u => u.Id == request.BuilderId && u.Type == "builder");
        if (builder == null) return null;

        return new BuildingDto(
            Guid.NewGuid().ToString(),
            request.Type,
            request.ResourceCategory,
            builder.System,
            builder.Planet,
            _clock.Now.AddMinutes(5),
            _clock
        );
    }

    public BuildingDto? GetBuilding(UserDto user, string buildingId, IUnitManager unitManager)
    {
        var building = FindBuilding(user, buildingId);
        if (building == null || unitManager.UnitIsMoving(user)) return null;

        
        if (!building.IsBuilt)
        {
            var buildCompleted = HandleBuildingCompletion(building, unitManager, user);
            if (!buildCompleted.Result) return null;
        }
        
        building.UpdateEstimateBuildTime();
        return building;
    }

    
    private BuildingDto? FindBuilding(UserDto user, string buildingId)
    {
        return user?.Buildings?.FirstOrDefault(b => b.Id == buildingId);
    }

    
    private async Task<bool> HandleBuildingCompletion(BuildingDto building, IUnitManager unitManager, UserDto user)
    {
        var remainingTime = building.EstimatedBuildTime - _clock.Now;

        if (remainingTime <= TimeSpan.FromSeconds(2))
        {
            await _clock.Delay(remainingTime.Value);
            return true;
        }
        
        if (unitManager.UnitIsMoving(user))
        {
            user.RemoveBuildingById(building.Id);
            return false;
        }

        return true;
    }

}
