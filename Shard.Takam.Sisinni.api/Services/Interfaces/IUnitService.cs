using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.Interfaces;

public interface IUnitService
{
    IEnumerable<UnitDto> GetUnitsForUser(string userId);
    UnitDto? GetUnitForUser(string userId, string unitId);
    Task<bool> UpdateUnitLocationAsync(string userId, string unitId, UnitDto newUnit);
    Task<UnitLocationDto?> GetUnitLocationAsync(string userId, string unitId);
    Task<UnitDto?> GetUnitForUserWithArrivalCheckAsync(string userId, string unitId);
    bool IsUnitMoving(UserDto user);
}



