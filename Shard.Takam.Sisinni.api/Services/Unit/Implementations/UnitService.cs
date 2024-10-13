using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Models.Request;
using Shard.Takam.Sisinni.Api.Services.Unit.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Unit.Implementations;

public class UnitService : IUnitService
{
    private readonly IUserManager _userManager;
    private readonly ISystemManager _systemManager;
    private readonly IClock _clock;
    private readonly IUnitManager _unitManager;

    public UnitService(
        IUserManager userManager, 
        IClock clock, 
        ISystemManager systemManager, 
        IUnitManager unitManager)
    {
        _userManager = userManager;
        _clock = clock;
        _systemManager = systemManager;
        _unitManager = unitManager;
    }

    public async Task<UnitDto?> GetUnitOfUserWithArrivalCheckAsync(string userId, string unitId)
    {
        return await _unitManager.HandleUnitArrivalCheckAsync(userId, unitId, _userManager);
    }

    public async Task<UnitLocationDto?> GetUnitLocationAsync(string userId, string unitId)
    {
        return await _unitManager.GetUnitLocationAsync(userId, unitId, _userManager, _systemManager);
    }

    public async Task<bool> UpdateUnitLocationAsync(string userId, string unitId, CreateUnitRequest unitRequest)
    {
        var newUnit = new UnitDto(unitRequest);
        return await _unitManager.UpdateUnitLocationAsync(userId, unitId, newUnit, _userManager);
    }

    public UnitDto SetAsNewUnit(CreateUnitRequest unitRequest) {
        return UnitDto.CreateUnit(unitRequest, _clock, true);
    }
}
