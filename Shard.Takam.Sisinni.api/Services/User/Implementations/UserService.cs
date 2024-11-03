using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Models.Request;
using IUserService = Shard.Takam.Sisinni.Api.Services.User.Interfaces.IUserService;

namespace Shard.Takam.Sisinni.Api.Services.User.Implementations;

public class UserService : IUserService
{
    private readonly ISystemManager _systemManager;
    private readonly IUserManager _userManager;

    public UserService(ISystemManager systemManager, IUserManager userManager)
    {
        _systemManager = systemManager;
        _userManager = userManager;
    }

    public UserDto? CreateUser(CreateUserRequest request, bool isAdmin)
    {
        var userDto = _userManager.HandleRequest(request);
        
        if (!_userManager.IsValidUser(userDto)) return null;

        var randomSystem = _systemManager.SelectRandomSystem();
        userDto.InitializeUnits(randomSystem);

        var user = _userManager.HandleUser(userDto, isAdmin);
        return user;
    }

    public UserDto? GetUserById(string userId)
    {
        return _userManager.GetUserById(userId);
    }

    public IEnumerable<UnitDto> GetUnitsOfUser(string userId)
    {
        return _userManager.GetUnitsOfUser(userId);
    }

    public UnitDto? GetUnitOfUser(string userId, string unitId)
    {
        return _userManager.GetUnitOfUser(userId, unitId); 
    }
    
    public async Task<bool> AddUnitToUser(string userId, string unitId, UnitDto updatedUnit)
    {
        return await _userManager.AddUserUnit(userId, unitId, updatedUnit);
    }

    public Task<UserDto?> SeekUnitOwner(CreateUnitRequest unitRequest) {
        return _userManager.GetUserByUnitIdAsync(unitRequest.Id);
    }
}
