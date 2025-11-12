using System.Text.RegularExpressions;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.User.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.User.Implementations;

public class UserValidator : IUserValidator
{
    private static readonly Regex UserIdValidationRegex = new(@"^[a-zA-Z0-9_-]+$", RegexOptions.Compiled);

    public bool IsValidUserId(string id)
    {
        return !string.IsNullOrEmpty(id) && UserIdValidationRegex.IsMatch(id);
    }

    public bool IsUserExisting(string userId, IEnumerable<UserDto> users)
    {
        return users.Any(u => u.Id == userId);
    }
}