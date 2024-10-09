using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.Api.Managers.User.Interfaces;

public interface IUserManager
{
    bool IsValidUser(UserDto user);
    UserDto? GetUserById(string userId);
    UnitDto? GetUnitOfUser(string userId, string unitId);
    IEnumerable<UnitDto> GetUnitsOfUser(string userId);
    bool UpdateUserUnit(string userId, string unitId, UnitDto updatedUnit);
    void AddUser(UserDto user);
    void UpdateUser(UserDto updatedUser);
}