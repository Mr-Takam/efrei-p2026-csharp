using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;

public interface IUnitManager
{
    Task<UnitDto?> HandleUnitArrivalCheckAsync(string userId, string unitId, IUserManager userManager);

    Task<UnitLocationDto?> GetUnitLocationAsync(string userId, string unitId, IUserManager userManager, ISystemManager systemManager);

   Task<bool> UpdateUnitLocationAsync(string userId, string unitId, UnitDto newUnit, IUserManager userManager);

   bool UnitIsMoving(UserDto user);
}