using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.Interfaces;

public interface IUserService
{
    UserDto CreateUser(UserDto userDto);
    UserDto? GetUserById(string userId);
    bool UpdateUserUnit(string userId, string unitId, UnitDto updatedUnit);
}


