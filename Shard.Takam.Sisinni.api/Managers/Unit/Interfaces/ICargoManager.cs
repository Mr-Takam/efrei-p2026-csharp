using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;

public interface ICargoManager
{
    bool CargoValidator(UserDto user, UnitDto cargo);
    Task<bool> HandleCargoLoading(UnitDto unit, UnitDto updatedUnit, UserDto user);
}