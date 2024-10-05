using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class UnitService : IUnitService
{
    private readonly IUserService _userService;
    private readonly IResourceManagementService _resourceManagementService;
    private readonly IClock _clock;

    public UnitService(IUserService userService, IClock clock, IResourceManagementService resourceManagementService)
    {
        _userService = userService;
        _clock = clock;
        _resourceManagementService = resourceManagementService;
    }


    public async Task<UnitDto?> GetUnitForUserWithArrivalCheckAsync(string userId, string unitId)
    {
        var unit = GetUnitForUser(userId, unitId);
        if (unit == null || unit.estimatedTimeOfArrival == null) return unit;

        var timeUntilArrival = unit.estimatedTimeOfArrival.Value - _clock.Now;

        if (timeUntilArrival > TimeSpan.FromSeconds(2))
        {
            return unit;
        }
        if (timeUntilArrival <= TimeSpan.FromSeconds(2) && timeUntilArrival > TimeSpan.Zero)
        {
            await _clock.Delay(timeUntilArrival);  
        }
        
        unit.LandOnPlanet();  
        _userService.UpdateUserUnit(userId, unitId, unit);  
        return unit;
    }

    public async Task<UnitLocationDto?> GetUnitLocationAsync(string userId, string unitId)
    {
        return await Task.Run(() =>
        {
            var unit = GetUnitForUser(userId, unitId);
            if (unit == null) return null;

            var unitLocation = new UnitLocationDto(unit.System, unit.DestinationPlanet);

            if (unit.Type == "builder")
            {
                return unitLocation;
            }

            var getResources = _resourceManagementService.GetResourcesByPlanetName(unitLocation.System, unitLocation.Planet);
            unitLocation.UpdateResources(getResources);

            return unitLocation;    
        });
    }

    public async Task<bool> UpdateUnitLocationAsync(string userId, string unitId, UnitDto newUnit)
    {
        var unit = GetUnitForUser(userId, unitId);
        if (unit == null) return false;
        
        unit.SetDestination(newUnit.DestinationSystem, newUnit.DestinationPlanet, CalculateEstimatedArrival(unit, newUnit));
        Task.Run(async () => await SimulateUnitMovement(unit));
        return _userService.UpdateUserUnit(userId, unitId, unit);
    }
    
    
    
    public IEnumerable<UnitDto> GetUnitsForUser(string userId)
         {
             var user = _userService.GetUserById(userId);
             return user?.Units ?? Enumerable.Empty<UnitDto>();
         }
     
    public  UnitDto? GetUnitForUser(string userId, string unitId)
         {
             var user = _userService.GetUserById(userId);
             return user?.Units.FirstOrDefault(u => u.Id == unitId);
         }
    
        
    private DateTime CalculateEstimatedArrival(UnitDto unit, UnitDto newUnit)
    {
        TimeSpan systemChangeDuration = unit.System != (newUnit.DestinationSystem ?? unit.System) // Si Destination null par défaut unit.system
            ? TimeSpan.FromMinutes(1) 
            : TimeSpan.Zero;

        TimeSpan planetEntryDuration = unit.Planet != newUnit.DestinationPlanet && newUnit.DestinationPlanet != null
            ? TimeSpan.FromSeconds(15)
            : TimeSpan.Zero;
        
        return _clock.Now.Add(systemChangeDuration).Add(planetEntryDuration);
    }
    
    private async Task SimulateUnitMovement(UnitDto unit)
    {
        var timeUntilArrival = unit.estimatedTimeOfArrival.Value - _clock.Now;
        if (timeUntilArrival <= TimeSpan.Zero)
        {
            unit.LandOnPlanet();
            return;
        }
        if (timeUntilArrival >= TimeSpan.FromMinutes(1))
        {
            // section critique du code
            await Task.Run(async () =>
            {
                Task.Delay(TimeSpan.FromMinutes(1));
                //unit.EnterNewSystem(); --> ça marche mais ponctuellement,
                //moveToSytem peu échoué uniquement lorsque l'ensemble des tests sont lancé et non individuellement
                unit.System = unit.DestinationSystem;
            });
            
            if (timeUntilArrival == TimeSpan.FromMinutes(1))
                return;
        }
        
        await Task.Delay(TimeSpan.FromSeconds(15));
        unit.LandOnPlanet();
    }
    
    public bool IsUnitMoving(UserDto user)
    {
        var builder = user?.Units.FirstOrDefault(u => u.Type == "builder");
        return builder?.estimatedTimeOfArrival > _clock.Now || builder.Planet == null;
    }
}




