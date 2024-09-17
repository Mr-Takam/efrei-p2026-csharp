using Microsoft.AspNetCore.Http;
using Shard.Takam.Sisini.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Shard.Takam.Sisinni.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.Api.Controllers;

[Route("/Users")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> CreateUser(string id, [FromBody] UserDto userDto)
    {
        // Validate that the ID in the URL matches the ID in the body
        if (id != userDto.Id)
        {
            return BadRequest("Inconsistent user ID.");
        }

        // Call the user service to create the user asynchronously
        var user = await _userService.CreateUserAsync(userDto);

        // If the user is null, return BadRequest (either invalid ID or user already exists)
        if (user == null)
        {
            return BadRequest("Invalid user ID or user already exists.");
        }

        // Return a 201 Created response with the new user's details
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(string id)
    {
        var user = await _userService.GetUserById(id);
        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }
}