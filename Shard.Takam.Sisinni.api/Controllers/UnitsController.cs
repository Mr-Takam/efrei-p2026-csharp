using Microsoft.AspNetCore.Authorization;
using Shard.Takam.Sisinni.Api.Services.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Shard.Takam.Sisinni.Api.Models.Request;
using Shard.Takam.Sisinni.Api.Services.Unit.Interfaces;

namespace Shard.Takam.Sisinni.Api.Controllers;

[Route("/users/{userId}")]
[ApiController]
public class UnitsController : ControllerBase
{
    private readonly IUnitService _unitService;
    private readonly IUserService _userService;
    private readonly Wormhole _wormhole;

    public UnitsController(IUnitService unitService, IUserService userService, Wormhole wormhole)
    {
        _unitService = unitService;
        _userService = userService;
        _wormhole = wormhole;
    }

    [HttpGet("Units")]
    public async Task<ActionResult<List<UnitDto>>> GetUnits(string userId)
    {
        var units = (_userService.GetUnitsOfUser(userId)).ToList();
        if (!units.Any())
        {
            return NotFound("No units found for the user.");
        }
        return units;
    }
    
    [HttpGet("Units/{unitId}")]
    public async Task<ActionResult<UnitDto>> GetUnit(string userId, string unitId)
    {
        var unit = await _unitService.GetUnitOfUserWithArrivalCheckAsync(userId, unitId);
        if (unit == null)return NotFound("Unit not found.");
        return unit; 
    }

    [HttpPut("Units/{unitId}")]
    public async Task<ActionResult<UnitDto>> UpdateUnitLocationAsync(string userId, string unitId, [FromBody] CreateUnitRequest unitRequest)
    {
        var isAdmin = User.IsInRole("Admin");
        var Shard = User.IsInRole("Shard");//test
        if (unitRequest == null || string.IsNullOrEmpty(unitRequest.System)) {
            return BadRequest(new { message = "System must be provided." });
        }

        if (isAdmin || unitRequest.Type == "cargo")
        {
            var newUnit = _unitService.SetAsNewUnit(unitRequest);
            if (newUnit.DestinationShard == "fake-remote") {
                Response.StatusCode = 308;
                Response.Headers["Location"] = _wormhole.GenerateUnitUrl(userId, unitId);
                return new EmptyResult(); 
            }
            if (!await _userService.AddUnitToUser(userId, unitId, newUnit)) return BadRequest();
            return newUnit;
        }
        
        var updated = await _unitService.UpdateUnitLocationAsync(userId, unitId, unitRequest);
        if (!updated)
        {
            var owner = _userService.SeekUnitOwner(unitRequest);
            if (owner.Result == null && unitRequest.ResourcesQuantity.Count() == 0) return Unauthorized();
            return BadRequest();
        }

        var updatedUnit = _userService.GetUnitOfUser(userId, unitId);
        return updatedUnit; 
    }

    [HttpGet("Units/{unitId}/location")]
    public async Task<ActionResult<UnitLocationDto>> GetUnitLocationAsync(string userId, string unitId)
    {
        var location = await _unitService.GetUnitLocationAsync(userId, unitId);
        if (location == null)
        {
            return NotFound("Unit or location not found.");
        }

        return location;
    }

    [HttpGet("Units/{unitId}/status")]
    public async Task<ActionResult<object>> GetUnitMovementStatus(string userId, string unitId)
    {
        var unit = _userService.GetUnitOfUser(userId, unitId);
        if (unit == null)
        {
            return NotFound("Unit not found.");
        }

        var status = new
        {
            unit.Id,
            unit.Type,
            InTransit = unit.IsInTransit(),
            unit.estimatedTimeOfArrival
        };

        return status; 
    }
}





