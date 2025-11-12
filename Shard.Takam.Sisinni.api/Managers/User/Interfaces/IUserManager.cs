using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Models.Request;
using Shard.Takam.Sisinni.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.Api.Managers.User.Interfaces;

public interface IUserManager
{
    bool IsValidUser(UserDto user);
    Task<List<UserDto>> GetAllUsersAsync();
    UserDto? GetUserById(string userId);
    UnitDto? GetUnitOfUser(string userId, string unitId);
    IEnumerable<UnitDto> GetUnitsOfUser(string userId);
    Task<bool> AddUserUnit(string userId, string unitId, UnitDto updatedUnit);
    UserDto HandleUser(UserDto user, bool isAdmin);
    void UpdateUser(UserDto updatedUser);
    UserDto HandleRequest(CreateUserRequest request);
    Task<UserDto?> GetUserByUnitIdAsync(string unitId);
}