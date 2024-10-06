using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shard.Takam.Sisinni.Api.Models;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Building.Interfaces;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Services.User.Interfaces;

namespace Shard.Takam.Sisinni.Api.Controllers;

[Route("/users/{userId}/buildings")]
[ApiController]
public class BuildingsController : ControllerBase
{
    private readonly IBuildingService _buildingService;
    private readonly IUserService _userService;

    public BuildingsController(IBuildingService buildingService, IUserService userService)
    {
        _buildingService = buildingService;
        _userService = userService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateBuilding(string userId, [FromBody] CreateBuildingRequest request)
    {
        var building = await _buildingService.CreateBuildingAsync(userId, request);

        if (building == null && _userService.GetUserById(userId) == null)
            return NotFound(new { message = "User not found." });

        if (building == null)
            return BadRequest(new { message = "Invalid request. Check builder or building type." });

        return CreatedAtAction(nameof(GetBuilding), new { userId, buildingId = building.Id }, building);
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<BuildingDto>>> GetAllBuildingsForUser(string userId)
    {
        var buildings = await _buildingService.GetBuildingsForUserAsync(userId);
    
        if (buildings == null)
        {
            return NotFound(new { message = "User not found or no buildings available." });
        }
        
        return buildings.ToList();
    }

    [HttpGet("{buildingId}")]
    public async Task<ActionResult<BuildingDto>> GetBuilding(string userId, string buildingId)
    {
        var building = await _buildingService.GetBuildingByIdAsync(userId, buildingId);

        if (building == null)
        {
            return NotFound(new { message = "Building not found." });
        }

        return building;
    }
}
