using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Models.Request;

namespace Shard.Takam.Sisinni.Api.Services.User.Interfaces;

public interface IUserService
{
    UserDto? CreateUser(CreateUserRequest request, bool isAdmin);
    UserDto? GetUserById(string userId);
    UnitDto? GetUnitOfUser(string userId, string unitId);
    IEnumerable<UnitDto> GetUnitsOfUser(string userId);
    Task<bool> AddUnitToUser(string userId, string unitId, UnitDto updatedUnit);
    Task<UserDto?> SeekUnitOwner(CreateUnitRequest unitRequest);
}