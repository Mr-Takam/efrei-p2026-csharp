using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Services.User.Interfaces;
using IResourceManager = Shard.Takam.Sisinni.Api.Managers.System.Interfaces.IResourceManager;

namespace Shard.Takam.Sisinni.Api.Managers.User.Implementations;

public class UserManager : IUserManager
{
    private readonly IUserValidator _userValidator;
    private readonly IResourceManager _resourceManager;
    private readonly List<UserDto> _users = new(); 

    public UserManager(IUserValidator userValidator, IResourceManager resourceManager)
    {
        _userValidator = userValidator;
        _resourceManager = resourceManager;
    }

    public bool IsValidUser(UserDto user)
    {
        return _userValidator.IsValidUserId(user.Id) && !_userValidator.IsUserExisting(user.Id, _users);
    }

    public UserDto? GetUserById(string userId)
    {
        var user = _users.FirstOrDefault(u => u.Id == userId);
        if (user == null) return null;
        
        Dictionary<string, int> resourcesInventory = new();
        foreach (var building in user.AvailableBuilding())
        {
            _resourceManager.ExtractResources(building, ref resourcesInventory);
        }

        user.CollectResources(resourcesInventory);
        

        return user;
    }
    
    public  IEnumerable<UnitDto> GetUnitsOfUser(string userId)
    {
        var user = GetUserById(userId); 
        return user?.Units ?? Enumerable.Empty<UnitDto>();
    }
    
    public  UnitDto? GetUnitOfUser(string userId, string unitId)
    {
        var user = GetUserById(userId); 
        return user?.Units.FirstOrDefault(u => u.Id == unitId);
    }

    public bool UpdateUserUnit(string userId, string unitId, UnitDto updatedUnit)
    {
        var user = GetUserById(userId);
        if (user == null) return false;

        var unit = user.Units.FirstOrDefault(u => u.Id == unitId);
        if (unit == null) return false;
        
        unit.ChangeSystem(updatedUnit.System);
        unit.ChangePlanet(updatedUnit.Planet);

        return true;
    }

    public void AddUser(UserDto user)
    {
        _users.Add(user);
    }
    
    public void UpdateUser(UserDto updatedUser)
    {
        var index = _users.FindIndex(u => u.Id == updatedUser.Id);
        _users[index] = updatedUser;
    }
}
