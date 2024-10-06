using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.Unit.Interfaces;

public interface IUnitService
{
    Task<UnitLocationDto?> GetUnitLocationAsync(string userId, string unitId);
    Task<UnitDto?> GetUnitOfUserWithArrivalCheckAsync(string userId, string unitId);
    Task<bool> UpdateUnitLocationAsync(string userId, string unitId, UnitDto newUnit);
}