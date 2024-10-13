using Shard.Takam.Sisinni.Api.Managers.Building.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Request;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Building.Interfaces;
using Shard.Takam.Sisinni.Api.Services.User.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Building.Implementations;

public class BuildingService : IBuildingService
{
    private readonly IUserService _userService;
    private readonly IUnitManager _unitService;
    private readonly IBuildingManager _buildingManager;
    private readonly IStarportManager _starportManager;
    private readonly IBuildingValidator _buildingValidator;

    public BuildingService(
        IUserService userService, 
        IUnitManager unitManager, 
        IBuildingManager buildingManager, 
        IStarportManager starportManager,
        IBuildingValidator buildingValidator)
    {
        _userService = userService;
        _unitService = unitManager;
        _buildingManager = buildingManager;
        _starportManager = starportManager;
        _buildingValidator = buildingValidator;
    }

    public async Task<BuildingDto?> CreateBuildingAsync(string userId, CreateBuildingRequest request)
    {
        var user = _userService.GetUserById(userId);
        if (user == null || !_buildingValidator.IsValid(request)) return null;

        var building = _buildingManager.CreateBuilding(request, user);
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
        return await _buildingManager.GetBuilding(user, buildingId, _unitService);
    }

    public UnitDto AddUnitToQueue(string userId, BuildingDto starport, string unitType)
    {
        return _starportManager.AddUnitToStarportQueue(userId, starport, unitType);
    }
}
