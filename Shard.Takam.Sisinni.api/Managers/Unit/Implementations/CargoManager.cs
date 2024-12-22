using Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Unit.Implementations;

public class CargoManager : ICargoManager
{
    private readonly ITravelManager _travelManager;
    
    public CargoManager(ITravelManager travelManager)
    {
        _travelManager = travelManager;
    }
    
    public async Task<bool> HandleCargoLoading(UnitDto unit, UnitDto updatedUnit, UserDto user)
    {
        if (unit != null)
        {
            updatedUnit.SetDestination(updatedUnit.DestinationSystem, updatedUnit.DestinationPlanet, _travelManager.CalculateEstimatedArrival(unit, updatedUnit));
            await _travelManager.SimulateUnitMovement(updatedUnit);
        }

            
        var deltaResources = EvaluateCargoResourcesDelta(updatedUnit, unit);
        
        if (IsCargoActionRequired(deltaResources)) {
            if (!HasStarportInSameLocation(user, updatedUnit)) return false;
            ManageRessources(user, deltaResources);
        }

        return true;
    }
    
    public bool CargoValidator(UserDto user, UnitDto cargo) {
        return cargo.ResourcesQuantity.All(item => 
            user.ResourcesQuantity.ContainsKey(item.Key) && user.ResourcesQuantity[item.Key] >= item.Value
        );
    }

    private bool HasStarportInSameLocation(UserDto user, UnitDto cargo) {
        return user.Buildings.Any(building => 
            building.Type == "starport" && 
            building.System == cargo.System && 
            building.Planet == cargo.Planet 
        );
    }

    private bool IsCargoActionRequired(Dictionary<string, int> deltaResources)
    {
        return deltaResources.Values.Any(value => value != 0);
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
}