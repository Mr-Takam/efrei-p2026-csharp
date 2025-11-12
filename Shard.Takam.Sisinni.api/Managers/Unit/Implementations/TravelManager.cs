using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Unit.Implementations;

public class TravelManager: ITravelManager
{
    private readonly IClock _clock;
    
    public TravelManager(IClock clock)
    {
        _clock = clock;
    }
    
    public DateTime CalculateEstimatedArrival(UnitDto unit, UnitDto newUnit)
    {
        TimeSpan systemChangeDuration = GetSystemChangeDuration(unit, newUnit);
        TimeSpan planetEntryDuration = GetPlanetEntryDuration(unit, newUnit);

        return _clock.Now.Add(systemChangeDuration).Add(planetEntryDuration);
    }

    public async Task SimulateUnitMovement(UnitDto unit)
    {
        var timeUntilArrival = unit.estimatedTimeOfArrival.Value - _clock.Now;
        
        if (timeUntilArrival <= TimeSpan.Zero)
        {
            unit.LandOnPlanet();
            return;
        }
        
        if (timeUntilArrival >= TimeSpan.FromMinutes(1))
        {
            await MoveToSystem(unit);
            if (timeUntilArrival == TimeSpan.FromMinutes(1)) return;
        }

        await EnterPlanet(unit);
    }

    public async Task ManageUnitArrivalAsync(UnitDto unit)
    {
        var timeUntilArrival = unit.estimatedTimeOfArrival.Value - _clock.Now;

        if (timeUntilArrival <= TimeSpan.FromSeconds(2) && timeUntilArrival > TimeSpan.Zero)
        {
                await _clock.Delay(timeUntilArrival);
        }
        
        if (unit.DestinationPlanet != null && timeUntilArrival <= TimeSpan.Zero) {
            unit.LandOnPlanet();
        }
    }
    
    private async Task MoveToSystem(UnitDto unit)
    {
        await Task.Run(async () =>
        {
            Task.Delay(TimeSpan.FromMinutes(1));
            unit.ReachDestinationSystem();
        });
        
    }
    private async Task EnterPlanet(UnitDto unit)
    {
        Task.Run(async () =>
        {
            await _clock.Delay(TimeSpan.FromSeconds(15));
            unit.LandOnPlanet();
        });
    }

    private TimeSpan GetSystemChangeDuration(UnitDto unit, UnitDto newUnit)
    {
        return unit.System != newUnit.DestinationSystem && newUnit.DestinationSystem!=null ? TimeSpan.FromMinutes(1) : TimeSpan.Zero;
    }
    private TimeSpan GetPlanetEntryDuration(UnitDto unit, UnitDto newUnit)
    {
        return unit.Planet != newUnit.DestinationPlanet && newUnit.DestinationPlanet != null ? TimeSpan.FromSeconds(15) : TimeSpan.Zero;
    }

    
}