using Microsoft.AspNetCore.Http.HttpResults;
using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Models;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;


namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class BuildingService : IBuildingService
{
    private readonly IUserService _userService;
    private readonly IUnitService _unitService;
    private readonly ISystemService _systemService;
    private readonly IClock _clock;
    private readonly List<string> _validBuildingTypes = new List<string> { "mine" };
    private readonly List<string> _validResourceCategories = new List<string> { "solid", "liquid", "gaseous" };

    public BuildingService(IUserService userService, IClock clock, IUnitService unitService)
    {
        _userService = userService;
        _clock = clock;
        _unitService = unitService;
    }
    
    public async Task<BuildingDto?> CreateBuildingAsync(string userId, CreateBuildingRequest request)
    {
        var user = _userService.GetUserById(userId);
        if (user == null) return null;

        var builder = user.Units.FirstOrDefault(u => u.Id == request.BuilderId && u.Type == "builder");
        
        if (builder == null || string.IsNullOrEmpty(builder.Planet)) return null;

        if (!IsValidBuildingType(request.Type) || !IsValidResourceCategory(request.ResourceCategory)) return null;

        var building = await Task.Run(() => CreateBuilding(request, builder));
        AddBuildingToUser(userId, user, building);

        return building;
    }
    public async Task<IEnumerable<BuildingDto>?> GetBuildingsForUserAsync(string userId)
    {
        var user = _userService.GetUserById(userId);
        return user?.Buildings?.ToList();
    }
    public async Task<BuildingDto?> GetBuildingByIdAsync(string userId, string buildingId)
    {
        var user = _userService.GetUserById(userId);
        var building = user?.Buildings?.FirstOrDefault(b => b.Id == buildingId);

        if (building == null) return null;
        
        var remainingTime = (building.EstimatedBuildTime - _clock.Now);
        if (!building.IsBuilt)
        {
            if (remainingTime <= TimeSpan.FromSeconds(2))
            { 
                _clock.Sleep(remainingTime.Value); 
            }
            else {
                if (_unitService.IsUnitMoving(user)) // en mouvement ou a quitté la planet
                {
                    user?.RemoveBuildingById(building.Id);
                    return null;
                }
                return building;
            }
        }
        
        if (_unitService.IsUnitMoving(user))//case leave planet instant
            return null; 
        
        building.EstimatedBuildTime = null;
        return building;
    }
    


    private BuildingDto CreateBuilding(CreateBuildingRequest request, UnitDto builder)
    {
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
    private void AddBuildingToUser(string userId, UserDto user, BuildingDto building)
    {
        user.AddBuilding(building);
    }
    private bool IsValidBuildingType(string type)
    {
        return _validBuildingTypes.Contains(type);
    }
    private bool IsValidResourceCategory(string resourceCategory)
    {
        return _validResourceCategories.Contains(resourceCategory);
    }
}
