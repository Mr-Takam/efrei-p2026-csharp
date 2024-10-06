using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.Api.Managers.Unit.Implementations;

public class UnitManager : IUnitManager
{
    private readonly IClock _clock;
    private readonly ITravelManager _travelManager;
    
    public UnitManager(IClock clock, ITravelManager travelManager)
    {
        _clock = clock;
        _travelManager = travelManager;
    }
    
    public async Task<UnitDto?> HandleUnitArrivalCheckAsync(string userId, string unitId, IUserManager userManager)
    {
        var unit = userManager.GetUnitOfUser(userId, unitId);
        if (unit == null || unit.estimatedTimeOfArrival == null) return unit;

        var timeUntilArrival = unit.estimatedTimeOfArrival.Value - _clock.Now;
        if (timeUntilArrival > TimeSpan.FromSeconds(2))
        {
            return unit;
        }
        if (timeUntilArrival <= TimeSpan.FromSeconds(2) && timeUntilArrival >= TimeSpan.Zero)
        {
            await _clock.Delay(timeUntilArrival);
            unit.LandOnPlanet();
        }
        
        userManager.UpdateUserUnit(userId, unitId, unit);
        return unit;
    }

    public async Task<UnitLocationDto?> GetUnitLocationAsync(string userId, string unitId, IUserManager userManager, ISystemManager systemManager)
    {
        var unit = userManager.GetUnitOfUser(userId, unitId);
        if (unit == null) return null;

        var location = new UnitLocationDto(unit.System, unit.Planet);
        var resources = systemManager.GetResourcesByPlanetName(unit.System, unit.Planet);
        
        if (unit.Type == "builder")
        {
            return location;
        }
        
        location.UpdateResources(resources);
        return location;
    }

    public async Task<bool> UpdateUnitLocationAsync(string userId, string unitId, UnitDto newUnit, IUserManager userManager)
    {
        var unit = userManager.GetUnitOfUser(userId, unitId);
        if (unit == null) return false;

        unit.SetDestination(newUnit.DestinationSystem, newUnit.DestinationPlanet, _travelManager.CalculateEstimatedArrival(unit, newUnit));
        await _travelManager.SimulateUnitMovement(unit);
        return userManager.UpdateUserUnit(userId, unitId, unit);
    }
    
    //idealement se débarasser de la nécessité de cette méthode || l'appeller CheckBuilderMovement
    public bool UnitIsMoving(UserDto user)
    {
        var builder = user?.Units.FirstOrDefault(u => u.Type == "builder");
        return builder?.estimatedTimeOfArrival > _clock.Now || builder.Planet == null;
    }
}
