using Microsoft.AspNetCore.Http;
using Shard.Takam.Sisini.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Shard.Takam.Sisinni.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.Api.Controllers;

[Route("/users/{userId}")]
[ApiController]
public class UnitsController : ControllerBase
{
    private readonly IUnitService _unitService;

    public UnitsController(IUnitService unitService)
    {
        _unitService = unitService;
    }

    [HttpGet("Units")]
    public async Task<IActionResult> GetUnits(string userId)
    {
        var units = await _unitService.GetUnitsForUserAsync(userId);
        if (!units.Any())
        {
            return NotFound("No units found for the user.");
        }
        return Ok(units);
    }

    [HttpGet("Units/{unitId}")]
    public async Task<IActionResult> GetUnit(string userId, string unitId)
    {
        var unit = await _unitService.GetUnitForUserAsync(userId, unitId);
        if (unit == null)
        {
            return NotFound("Unit not found.");
        }

        return Ok(unit);
    }

    [HttpPut("Units/{unitId}")]
    public async Task<IActionResult> UpdateUnitLocation(string userId, string unitId, [FromBody] UnitLocationDto locationDto)
    {
        var updated = await _unitService.UpdateUnitLocationAsync(userId, unitId, locationDto);
        if (!updated)
        {
            return BadRequest(new { message = "Invalid unit or location." });
        }

        var updatedUnit = await _unitService.GetUnitForUserAsync(userId, unitId);

        return Ok(updatedUnit);
    }




    [HttpGet("Units/{unitId}/location")]
    public async Task<IActionResult> GetUnitLocation(string userId, string unitId)
    {
        var location = await _unitService.GetUnitLocationAsync(userId, unitId);
        if (location == null)
        {
            return NotFound("Unit or location not found.");
        }

        return Ok(location);
    }
}


