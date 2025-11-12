﻿using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using System.Text.RegularExpressions;
using Shard.Takam.Sisini.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class UserService : IUserService
{
    private readonly ISystemService _systemService;
    private readonly List<UserDto> _users = new();
    private static readonly Regex UserIdValidationRegex = new(@"^[a-zA-Z0-9_-]+$", RegexOptions.Compiled);

    public UserService(ISystemService systemService)
    {
        _systemService = systemService;
    }

    
    public UserDto? CreateUser(UserDto userDto)
    {
        if (IsUserExisting(userDto.Id) || !IsValidUserId(userDto.Id)) return null;
       
        var randomSystem = SelectRandomSystem();
        userDto.InitializeUnits(randomSystem);

        AddUser(userDto);
        return userDto;
    }
    
    private bool IsUserExisting(string userId) => _users.Any(u => u.Id == userId);
    private bool IsValidUserId(string id) => !string.IsNullOrEmpty(id) && UserIdValidationRegex.IsMatch(id);
    
    
    
    private SystemDto SelectRandomSystem()
    {
        var allSystems = _systemService.GetUnivers().ToList();

        if (!allSystems.Any())
            throw new InvalidOperationException("No systems are available to assign to the user.");

        var randomIndex = Random.Shared.Next(allSystems.Count);
        var randomSystem = allSystems[randomIndex];

        return new SystemDto(randomSystem.Name, randomSystem.Planets);
    }

    
    private void AddUser(UserDto user) => _users.Add(user);

    public UserDto? GetUserById(string userId)
    {
        return _users?.Find(user => user.Id == userId);
    }

    public bool UpdateUserUnit(string userId, string unitId, UnitDto updatedUnit)
    {
        var user = GetUserById(userId);
        if (user == null) return false;
        
        var unit = user.Units.FirstOrDefault(u => u.Id == unitId);
        if (unit == null) return false;

        unit.ChangeSystem(updatedUnit.System);
        unit.ChangePlanet(updatedUnit.Planet);

        return true;
    }
}




