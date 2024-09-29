using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.Api.Controllers
{
    [Route("/users/{userId}")]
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

        [HttpPost("buildings")]
        public async Task<IActionResult> CreateBuilding(string userId, [FromBody] BuildingDto buildingDto)
        {
            var userExists = await _userService.GetUserById(userId);
            if (userExists == null)
            {
                return NotFound($"User with ID {userId} not found.");
            }

            var createdBuilding = await _buildingService.CreateBuildingAsync(userId, buildingDto);

            if (createdBuilding == null)
            {
                // If the builder is not found or the builder is not on a planet, return BadRequest
                return BadRequest("Invalid builder or the builder is not over a planet.");
            }

            return StatusCode(201, createdBuilding);
        }

    }
}
