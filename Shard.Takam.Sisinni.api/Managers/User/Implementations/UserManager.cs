using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Models.Request;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Services.User.Interfaces;
using IResourceManager = Shard.Takam.Sisinni.Api.Managers.System.Interfaces.IResourceManager;

namespace Shard.Takam.Sisinni.Api.Managers.User.Implementations;

public class UserManager : IUserManager
{
    private readonly IUserValidator _userValidator;
    private readonly IResourceManager _resourceManager;
    private readonly ICargoManager _cargoManager;
    private readonly List<UserDto> _users = new(); 

    public UserManager(IUserValidator userValidator, IResourceManager resourceManager, ICargoManager cargoManager)
    {
        _userValidator = userValidator;
        _resourceManager = resourceManager;
        _cargoManager = cargoManager;
    }

    public bool IsValidUser(UserDto user)
    {
        return _userValidator.IsValidUserId(user.Id);
    }

    public UserDto? GetUserById(string userId) {
        var user = _users.FirstOrDefault(u => u.Id == userId);
        if (user == null) return null;

        var resourcesInventory = _resourceManager.ResourceInventoryHandler(user);
        user.CollectResources(resourcesInventory);

        return user;
    }
    
    public async Task<List<UserDto>> GetAllUsersAsync() {
        return await Task.FromResult(_users);
    }
    
    public  IEnumerable<UnitDto> GetUnitsOfUser(string userId) {
        var user = GetUserById(userId); 
        return user?.Units ?? Enumerable.Empty<UnitDto>();
    }
    
    public  UnitDto? GetUnitOfUser(string userId, string unitId) {
        var user = GetUserById(userId); 
        return user?.Units.FirstOrDefault(u => u.Id == unitId);
    }

    public async Task<bool> AddUserUnit(string userId, string unitId, UnitDto updatedUnit)
    {
        var user = GetUserById(userId);
        if (user == null) return false;
        
        
        var unit = user.Units.FirstOrDefault(u => u.Id == unitId);
        if (unit == null) {
            if (updatedUnit.Type == "cargo" && !_cargoManager.CargoValidator(user, updatedUnit)) return false;
            user.AddUnit(updatedUnit);
        }
        else {
            unit.ChangeSystem(updatedUnit.System);
            unit.ChangePlanet(updatedUnit.Planet);
        }

        if (updatedUnit.Type == "cargo") return await _cargoManager.HandleCargoLoading(unit, updatedUnit, user);
        
        return true;
    }

    
    public UserDto HandleUser(UserDto user, bool isAdmin)
    {
        var existingUser = _users.FirstOrDefault(u => u.Id == user.Id);
        if (existingUser != null) {
            if (isAdmin) {
                existingUser.ResourcesQuantity = user.ResourcesQuantity;
            }
            return existingUser;
        }
        AddUser(user);
        return user;
    }

    private void AddUser(UserDto user) {
        _users.Add(user);
    }
    
    public void UpdateUser(UserDto updatedUser) {
        var index = _users.FindIndex(u => u.Id == updatedUser.Id);
        _users[index] = updatedUser;
    }

    public UserDto HandleRequest(CreateUserRequest request)
    {
        if (request.ResourcesQuantity == null) return new UserDto(request.Id, request.Pseudo);
        return new UserDto(request.Id, request.Pseudo, request.ResourcesQuantity);
    }
    
    public async Task<UserDto?> GetUserByUnitIdAsync(string unitId) {
        var user = _users.FirstOrDefault(u => u.Units.Any(unit => unit.Id == unitId));
        return await Task.FromResult(user);
    }
}
