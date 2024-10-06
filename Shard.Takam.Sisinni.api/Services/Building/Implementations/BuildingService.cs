using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.Building.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Models;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Building.Interfaces;
using Shard.Takam.Sisinni.Api.Services.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Services.User.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Building.Implementations;

public class BuildingService : IBuildingService
{
    private readonly IUserService _userService;
    private readonly IUnitManager _unitService;
    private readonly IClock _clock;
    private readonly IBuildingManager _buildingManager;
    private readonly IBuildingValidator _buildingValidator;

    public BuildingService(
        IUserService userService, 
        IUnitManager unitManager, 
        IClock clock, 
        IBuildingManager buildingManager, 
        IBuildingValidator buildingValidator)
    {
        _userService = userService;
        _unitService = unitManager;
        _clock = clock;
        _buildingManager = buildingManager;
        _buildingValidator = buildingValidator;
    }

    public async Task<BuildingDto?> CreateBuildingAsync(string userId, CreateBuildingRequest request)
    {
        var user = _userService.GetUserById(userId);
        if (user == null || !_buildingValidator.IsValid(request)) return null;

        var building = _buildingManager.CreateBuilding(request, user, _clock);
        user.AddBuilding(building);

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
        return _buildingManager.GetBuilding(user, buildingId, _unitService);
    }
}
