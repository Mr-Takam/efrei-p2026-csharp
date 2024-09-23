﻿using Shard.Takam.Sisini.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using System.Text.RegularExpressions;

namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class UserService : IUserService
{
    private readonly ISystemService _systemService;
    private readonly List<UserDto> _users = new();
    private static readonly Regex UserIdValidationRegex = new Regex(@"^[a-zA-Z0-9_-]+$", RegexOptions.Compiled);
    
    public UserService(ISystemService systemService)
    {
        _systemService = systemService;
    }


    public async Task<UserDto?> CreateUserAsync(string id, string pseudo)
    {
        if (!ValidateUserId(id))
        {
            return null;
        }
        
        var userDto = new UserDto
        {
            Id = id,
            Pseudo = pseudo
        };
        return await CreateUserAsync(userDto);
    }


    public async Task<UserDto?> CreateUserAsync(UserDto userDto)
    {
        if (IsUserExisting(userDto.Id) || !ValidateUserId(userDto.Id))
        {
            return null; 
        }

        var randomSystem = SelectRandomSystem();

        var newUser = CreateNewUser(userDto, randomSystem);

        AddUser(newUser);

        return newUser;
    }

    private bool ValidateUserId(string id)
    {
        return !string.IsNullOrEmpty(id) && UserIdValidationRegex.IsMatch(id);
    }

    private bool IsUserExisting(string userId)
    {
        return _users.Any(u => u.Id == userId);
    }

    private SystemDto SelectRandomSystem()
    {
        var allSystems = _systemService.GetAllSystems().ToList();

        if (!allSystems.Any())
        {
            throw new InvalidOperationException("No systems are available to assign to the user.");
        }

        var random = new Random();
        return allSystems[random.Next(allSystems.Count)];
    }

    private UserDto CreateNewUser(UserDto userDto, SystemDto system)
    {
        return new UserDto
        {
            Id = userDto.Id,
            Pseudo = userDto.Pseudo,
            DateOfCreation = DateTime.UtcNow,
            Units = new List<UnitDto>
            {
                new UnitDto
                {
                    Id = Guid.NewGuid().ToString(),
                    System = system.Name,  
                    Type = "scout"
                },
                            
                new UnitDto
                {
                    Id = Guid.NewGuid().ToString(),
                    System = system.Name,
                    Type = "builder"
                }
            }
        };
    }

    private void AddUser(UserDto user)
    {
        _users.Add(user);
    }
    
    public async Task<UserDto?> GetUserById(string userId)
    {
        return _users.FirstOrDefault(u => u.Id == userId);
    }

    public async Task<bool> UpdateUserAsync(string userId, string unitId, UnitDto updatedUnit)
    {
        var user = await GetUserById(userId);
        if (user == null)
        {
            return false;
        }

        var unit = user.Units.FirstOrDefault(u => u.Id == unitId);
        if (unit == null)
        {
            return false;
        }

        unit.System = updatedUnit.System;
        unit.Planet = updatedUnit.Planet;

        return true;
    }


    public async Task<bool> UpdateUserAsync(string userId, UserDto updatedUser)
    {
        var user = await GetUserById(userId);
        if (user == null) return false;

        user.Units = updatedUser.Units;
        user.Buildings = updatedUser.Buildings;

        return true;
    }
}


