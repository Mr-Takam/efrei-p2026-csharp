using Shard.Takam.Sisinni.Api.Managers.Building.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Building.Implementations;

public class StarportManager:IStarportManager
{
    private static Dictionary<string, List<UnitDto>> _starportQueues = new();
    private readonly IUserResourceManager _userResourceManager;
    
    public StarportManager(IUserResourceManager userResourceManager)
    {
        _userResourceManager = userResourceManager;
    }
    
    public UnitDto AddUnitToStarportQueue(string userId, BuildingDto starport, string unitType)
    {
        _userResourceManager.HandleUserResourceConsumption(userId, unitType);
        if (!_starportQueues.ContainsKey(starport.Id))
            _starportQueues[starport.Id] = new List<UnitDto>();
        
        var queueItem = new UnitDto(starport.System, starport.Planet, unitType);
        _starportQueues[starport.Id].Add(queueItem);

        return queueItem;
    }
}