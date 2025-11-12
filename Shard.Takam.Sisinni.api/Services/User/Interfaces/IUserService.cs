using Shard.Takam.Sisinni.Api.Models.Dtos;
namespace Shard.Takam.Sisinni.Api.Services.User.Interfaces;

public interface IUserService
{
    UserDto? CreateUser(UserDto userDto);
    UserDto? GetUserById(string userId);
    UnitDto? GetUnitOfUser(string userId, string unitId);
    IEnumerable<UnitDto> GetUnitsOfUser(string userId);
}