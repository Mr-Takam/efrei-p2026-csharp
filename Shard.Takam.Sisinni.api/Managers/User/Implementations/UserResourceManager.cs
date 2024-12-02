using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.User.Implementations;

public class UserResourceManager:IUserResourceManager
{
    private readonly IUserManager _userManager;

    public UserResourceManager(IUserManager userManager)
    {
        _userManager = userManager;
    }
    
    public void HandleUserResourceConsumption(string userId, string unitType)
    {
        var user = _userManager.GetUserById(userId);
        
        if (user == null)
            throw new InvalidOperationException("User not found.");
        
        var resourcesRequired = GetRequiredResourcesForUnit(unitType);

        ValidateUserHasEnoughResources(user, resourcesRequired, unitType);
        DeductResourcesFromUser(user, resourcesRequired);
        
        _userManager.UpdateUser(user);
    }
    
    private Dictionary<string, int> GetRequiredResourcesForUnit(string unitType)
    {
        return unitType.ToLower() switch
        {
            "scout" => new Dictionary<string, int> { { "carbon", 5 }, { "iron", 5 } },
            "builder" => new Dictionary<string, int> { { "carbon", 5 }, { "iron", 10 } },
            "fighter" => new Dictionary<string, int> { { "iron", 20 }, { "aluminium", 10 } },
            "bomber" => new Dictionary<string, int> { { "iron", 30 }, { "titanium", 10 } },
            "cruiser" => new Dictionary<string, int> { { "iron", 60 }, { "gold", 20 } },
            "cargo" => new Dictionary<string, int>{{ "carbon", 10 }, { "iron", 10 }, { "gold", 5 }},
            _ => throw new InvalidOperationException($"Unknown unit type: {unitType}")
        };
    }
    
    private void ValidateUserHasEnoughResources(UserDto user, Dictionary<string, int> resourcesRequired, string unitType)
    {
        foreach (var resource in resourcesRequired)
        {
            if (user.GetResourceQuantity(resource.Key) < resource.Value)
            {
                throw new InvalidOperationException($"Not enough {resource.Key} to create {unitType}.");
            }
        }
    }
    
    private void DeductResourcesFromUser(UserDto user, Dictionary<string, int> resourcesRequired)
    {
        foreach (var resource in resourcesRequired)
        {
            user.DeductResource(resource.Key, resource.Value);
        }
    }
}