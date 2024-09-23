﻿using Microsoft.AspNetCore.Http;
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
        if (id != userDto.Id)
        {
            return BadRequest("Inconsistent user ID.");
        }

        var user = await _userService.CreateUserAsync(userDto);

        if (user == null)
        {
            return BadRequest("Invalid user ID or user already exists.");
        }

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
