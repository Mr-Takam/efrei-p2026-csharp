namespace Shard.Takam.Sisinni.Api.Services.Implementations;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class BuildingService : IBuildingService
{
    private readonly IUserService _userService;

    public BuildingService(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<BuildingDto> CreateBuildingAsync(string userId, BuildingDto buildingDto)
    {
        var user = await _userService.GetUserById(userId);
        if (user == null) return null;

        if (buildingDto.Type != "mine")
        {
            return null;  
        }

        buildingDto.Id = Guid.NewGuid().ToString();

        var builder = user.Units.FirstOrDefault(u => u.Id == buildingDto.BuilderId);
        if (builder == null || builder.Planet == null)  // Check if builder or builder.Planet is null
        {
            return null;  // Return null if no builder is found or if the builder is not on a planet
        }

        buildingDto.System = builder.System;
        buildingDto.Planet = builder.Planet;

        user.Buildings.Add(buildingDto);
        await _userService.UpdateUserAsync(userId, user);

        return buildingDto;  
    }

}