using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.Interfaces;

public interface IUserService
{
    Task<UserDto?> CreateUserAsync(UserDto userDto);
    Task<UserDto?> CreateUserAsync(string id, string pseudo);
    Task<UserDto?> GetUserById(string userId);
    Task<bool> UpdateUserAsync(string userId, string unitId, UnitDto updatedUnit);
    Task<bool> UpdateUserAsync(string userId, UserDto updatedUser);
}


