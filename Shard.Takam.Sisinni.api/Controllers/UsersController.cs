using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Shard.Takam.Sisinni.Api.Models.Request;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Services.User.Interfaces;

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
    public async Task<IActionResult> CreateUser(string id, [FromBody] CreateUserRequest request)
    {
        var isAdmin = User.IsInRole("Admin");
        
        if (id != request.Id) {
            return BadRequest("Inconsistent user ID.");
        }

        var user = _userService.CreateUser(request, isAdmin);

        if (user == null) {
            return BadRequest("Invalid user ID or user already exists.");
        }

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(string id)
    {
        var user = _userService.GetUserById(id);
        if (user == null)
        {
            return NotFound();
        }
        return user; 
    }
}
