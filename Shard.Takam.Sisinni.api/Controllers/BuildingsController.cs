using Microsoft.AspNetCore.Mvc;
using Shard.Takam.Sisinni.Api.Models.Request;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Building.Interfaces;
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
    
    [HttpPost("{starportId}/queue")]
    public async Task<ActionResult<UnitDto>> AddUnitToQueue(string userId, string starportId, [FromBody] CreateUnitQueueRequest queueRequest)
    {
        var starport = await _buildingService.GetBuildingByIdAsync(userId, starportId);
        
        if (starport == null) return NotFound();
        
        if (starport.IsBuilt == false || starport.Type != "starport") return BadRequest(new { message = "Starport not found or invalid type." });
      
        try
        {
            var addedUnit = _buildingService.AddUnitToQueue(userId, starport, queueRequest.Type);
            return addedUnit;  
        }
        catch (InvalidOperationException ex) 
        {
            return BadRequest(new { message = "Not enough iron to create the unit." });
        }
    }
}
