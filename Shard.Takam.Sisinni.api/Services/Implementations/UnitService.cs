using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using System;

namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class UnitService : IUnitService
{
    private readonly IUserService _userService;
    private readonly IClock _clock;

    public UnitService(IUserService userService, IClock clock)
    {
        _userService = userService;
        _clock = clock; 
    }

    public async Task<IEnumerable<UnitDto>> GetUnitsForUserAsync(string userId)
    {
        var user = await _userService.GetUserById(userId);
        return user?.Units ?? Enumerable.Empty<UnitDto>();
    }

    public async Task<UnitDto?> GetUnitForUserAsync(string userId, string unitId)
    {
        var user = await _userService.GetUserById(userId);
        return user?.Units.FirstOrDefault(u => u.Id == unitId);
    }
    
    
    public async Task<UnitDto?> GetUnitForUserWithArrivalCheckAsync(string userId, string unitId)
    {
        var unit = await GetUnitForUserAsync(userId, unitId);

        if (unit == null)
        {
            return null;
        }

        if (unit.estimatedTimeOfArrival <= _clock.Now || unit.estimatedTimeOfArrival == null)
        {
            return unit;
        }

        var timeUntilArrival = unit.estimatedTimeOfArrival - _clock.Now;

        // Si l'arrivée est dans plus de 2 secondes, retourner l'unité immédiatement
        if (timeUntilArrival > TimeSpan.FromSeconds(2))
        {
            return unit;
        }

        // Si l'arrivée est dans 2 secondes ou moins, lancer une tâche asynchrone
        return await Task.Run(async () =>
        {
            await _clock.Delay((int)timeUntilArrival.Value.TotalMilliseconds);
        
            unit.Planet = unit.DestinationPlanet;
            unit.DestinationPlanet = null;

            if (unit.System != unit.DestinationSystem && unit.DestinationSystem != null)
            {
                unit.System = unit.DestinationSystem;
                unit.DestinationSystem = null;
            }

            await _userService.UpdateUserAsync(userId, unitId, unit);
            return unit;
        });
    }
    
    public async Task<UnitLocationDto?> GetUnitLocationAsync(string userId, string unitId)
    {
        var unit = await GetUnitForUserAsync(userId, unitId);
        if (unit == null)
        {
            return null;
        }

        if (unit.Type == "builder")
        {
            return new UnitLocationDto
            {
                System = unit.System,
                Planet = unit.DestinationPlanet,
                ResourcesQuantity = null
            };
        }
        
        var resourceGenerator = new RandomShareComputer(new Random());
        var generatedResources = resourceGenerator.GenerateResources(100);

        var resourcesDict = generatedResources.ToDictionary(
            kvp => kvp.Key.ToString().ToLowerInvariant(),
            kvp => kvp.Value
        );
            
        return new UnitLocationDto
        {
            System = unit.System,
            Planet = unit.DestinationPlanet,
            ResourcesQuantity = resourcesDict
        }; 
    }


    public async Task<bool> UpdateUnitLocationAsync(string userId, string unitId, UnitDto newUnit)
    {
        var unit = await GetUnitForUserAsync(userId, unitId);
        if (unit == null)
        {
            return false;
        }

        unit.DestinationSystem = newUnit.DestinationSystem;
        unit.DestinationPlanet = newUnit.DestinationPlanet;
        unit.Planet = null;

        TimeSpan systemChangeDuration = TimeSpan.Zero;
        TimeSpan planetEntryDuration = TimeSpan.FromSeconds(15);

        if (unit.System != newUnit.DestinationSystem)
        {
            systemChangeDuration = TimeSpan.FromMinutes(1);
        }

        unit.estimatedTimeOfArrival = _clock.Now.Add(systemChangeDuration).Add(planetEntryDuration);

        // Créer la minuterie pour simuler le déplacement
        if (systemChangeDuration > TimeSpan.Zero)
        {
            _clock.CreateTimer(async state =>
            {
                unit.System = unit.DestinationSystem;
                unit.DestinationSystem = null;
                await _userService.UpdateUserAsync(userId, unitId, unit);

                _clock.CreateTimer(async _ =>
                {
                    unit.Planet = unit.DestinationPlanet;
                    unit.DestinationPlanet = null;
                    await _userService.UpdateUserAsync(userId, unitId, unit);

                }, null, planetEntryDuration, TimeSpan.FromMilliseconds(-1));

            }, null, systemChangeDuration, TimeSpan.FromMilliseconds(-1));
        }
        else
        {
            // Directement entrer dans le système si pas de changement de système
            _clock.CreateTimer(async _ =>
            {
                unit.Planet = unit.DestinationPlanet;
                unit.DestinationPlanet = null;
                await _userService.UpdateUserAsync(userId, unitId, unit);

            }, null, planetEntryDuration, TimeSpan.FromMilliseconds(-1));
        }
        return await _userService.UpdateUserAsync(userId, unitId, unit);
    }


}


