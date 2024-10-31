using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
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
    private readonly List<UserDto> _users = new(); 

    public UserManager(IUserValidator userValidator, IResourceManager resourceManager)
    {
        _userValidator = userValidator;
        _resourceManager = resourceManager;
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

    public bool AddUserUnit(string userId, string unitId, UnitDto updatedUnit)
    {
        var user = GetUserById(userId);
        if (user == null) return false;
        
        
        var unit = user.Units.FirstOrDefault(u => u.Id == unitId);
        if (unit == null) {
            if (updatedUnit.Type == "cargo" && !CargoValidator(user, updatedUnit)) return false;
            user.AddUnit(updatedUnit);
        }
        else {
            unit.ChangeSystem(updatedUnit.System);
            unit.ChangePlanet(updatedUnit.Planet);
        }

        if (updatedUnit.Type == "cargo") {
            var deltaResources = EvaluateCargoResourcesDelta(updatedUnit, unit);
            ManageRessources(user, deltaResources);
        }
        
        return true;
    }

    private bool CargoValidator(UserDto user, UnitDto cargo) {
        return cargo.ResourcesQuantity.All(item => 
            user.ResourcesQuantity.ContainsKey(item.Key) && user.ResourcesQuantity[item.Key] >= item.Value
        ) && HasStarportInSameLocation(user, cargo);
    }

    private bool HasStarportInSameLocation(UserDto user, UnitDto cargo) {
        return user.Buildings.Any(building => 
            building.Type == "starport" && 
            building.System == cargo.System && 
            building.Planet == cargo.Planet
        );
    }

    private Dictionary<string, int> EvaluateCargoResourcesDelta(UnitDto cargoCurrentResources, UnitDto? cargoPreviousResources)
    {
        if (cargoPreviousResources == null) return cargoCurrentResources.ResourcesQuantity;
        
        var deltaResources = cargoCurrentResources.ResourcesQuantity?
            .Select(currentResource =>
            {
                int previousQuantity = cargoPreviousResources.ResourcesQuantity.ContainsKey(currentResource.Key)
                    ? cargoPreviousResources.ResourcesQuantity[currentResource.Key]
                    : 0;
                return new { currentResource.Key, Delta = currentResource.Value - previousQuantity };
            })
            .Concat(
                cargoPreviousResources.ResourcesQuantity
                    .Where(previousResource => !cargoCurrentResources.ResourcesQuantity.ContainsKey(previousResource.Key))
                    .Select(previousResource => new { Key = previousResource.Key, Delta = -previousResource.Value })
            )
            .ToDictionary(x => x.Key, x => x.Delta);

        return deltaResources;
    }
    
    private void ManageRessources(UserDto user, Dictionary<string, int> cargoResources)
    {
        user.ResourcesQuantity = user.ResourcesQuantity.ToDictionary(
            item => item.Key, 
            item => cargoResources.ContainsKey(item.Key) 
                ? item.Value - cargoResources[item.Key] 
                : item.Value
        );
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

    private void AddUser(UserDto user)
    {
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
