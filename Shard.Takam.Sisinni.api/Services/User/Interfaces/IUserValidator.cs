using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Services.User.Interfaces;

public interface IUserValidator
{
    bool IsValidUserId(string id);
    bool IsUserExisting(string userId, IEnumerable<UserDto> users);
}