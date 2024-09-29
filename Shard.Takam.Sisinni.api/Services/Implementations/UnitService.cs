using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class UnitService : IUnitService
{
    private readonly IUserService _userService;
    private readonly MapGenerator _mapGenerator;

    public UnitService(IUserService userService, MapGenerator mapGenerator)
    {
        _userService = userService;
        _mapGenerator = mapGenerator;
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


    public async Task<UnitLocationDto?> GetUnitLocationAsync(string userId, string unitId)
    {
        var unit = await GetUnitForUserAsync(userId, unitId);
        if (unit == null)
        {
            return null;
        }

        var random = _mapGenerator.Generate().Systems.First().Planets.First(); 

        return new UnitLocationDto
        {
            System = unit.System,  
            Planet = unit.Planet,  
            ResourcesQuantity = random.ResourceQuantity.ToDictionary(kvp => kvp.Key.ToString().ToLowerInvariant(), kvp => kvp.Value)  
        };
    }


    public async Task<bool> UpdateUnitLocationAsync(string userId, string unitId, UnitLocationDto locationDto)
    {
        var unit = await GetUnitForUserAsync(userId, unitId);
        if (unit == null)
        {
            return false;
        }

        unit.System = locationDto.System;


        if (!string.IsNullOrEmpty(locationDto.Planet))
        {
            unit.Planet = locationDto.Planet;
        }
        else
        {
            Console.WriteLine("Planet is null or empty, keeping the current planet.");
        }

        return await _userService.UpdateUserAsync(userId, unitId, unit);
    }
}
