﻿using Microsoft.AspNetCore.Http;
using Shard.Takam.Sisini.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Services.Implementations;

namespace Shard.Takam.Sisinni.Api.Controllers;

[Route("/users/{userId}")]
[ApiController]
public class UnitsController : ControllerBase
{
    private readonly IUnitService _unitService;
    private readonly IUserService _userService; 

    public UnitsController(IUnitService unitService, IUserService userService)
    {
        _unitService = unitService;
        _userService = userService; 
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
    public Task<IActionResult> GetUnit(string userId, string unitId)
    {
        // Retourner la tâche sans attendre, cela permet au contrôleur d'attendre que la tâche soit terminée
        return _unitService.GetUnitForUserWithArrivalCheckAsync(userId, unitId)
            .ContinueWith(task =>
            {
                if (task.Result == null)
                {
                    return (IActionResult)NotFound("Unit not found.");
                }

                return Ok(task.Result);
            });
    }


    [HttpPut("Units/{unitId}")]
    public async Task<IActionResult> UpdateUnitLocationAsync(string userId, string unitId, [FromBody] UnitDto newUnit)
    {
        if (newUnit == null || string.IsNullOrEmpty(newUnit.System))
        {
            return BadRequest(new { message = "System must be provided." });
        }

        
        var updated = await _unitService.UpdateUnitLocationAsync(userId, unitId, newUnit);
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
    
    
    [HttpGet("Units/{unitId}/status")]
    public async Task<IActionResult> GetUnitMovementStatus(string userId, string unitId)
    {
        var unit = await _unitService.GetUnitForUserAsync(userId, unitId);
        if (unit == null)
        {
            return NotFound("Unit not found.");
        }

        var status = new
        {
            unit.Id,
            unit.Type,
            InTransit = unit.DestinationSystem != null,
            unit.estimatedTimeOfArrival
        };

        return Ok(status);
    }
    
}





