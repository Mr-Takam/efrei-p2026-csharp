﻿using Microsoft.AspNetCore.Mvc;
using Moq;
using Shard.Takam.Sisini.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Controllers;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Interfaces;

namespace Shard.Takam.Sisinni.UnitTests.Tests;


[TestFixture]
public class UserServiceTests
{
    private UserService _userService;
    private Mock<ISystemService> _systemServiceMock;

    [SetUp]
    public void Setup()
    {
        _systemServiceMock = new Mock<ISystemService>();
        _systemServiceMock.Setup(service => service.GetAllSystems())
            .Returns(new List<SystemDto> 
            {
                new SystemDto { Name = "System1", Planets = new List<PlanetDto>() }
            });

        _userService = new UserService(_systemServiceMock.Object);
    }

    [Test]
    public async Task CreateUserAsync_InvalidUserId_ReturnsNull()
    {
        string invalidUserId = "'invalidId'"; 
        string pseudo = "johny";

        var userDto = new UserDto
        {
            Id = invalidUserId,
            Pseudo = pseudo
        };

        var result = await _userService.CreateUserAsync(userDto);

        Assert.IsNull(result, "Expected null when creating a user with an invalid ID.");
    }


    [Test]
    public async Task CreateUserAsync_ValidId_CreatesUser()
    {
        string validUserId = "validUser123";
        string pseudo = "johny";

        var result = await _userService.CreateUserAsync(validUserId, pseudo);

        Assert.IsNotNull(result);
        Assert.That(result.Id, Is.EqualTo(validUserId));
        Assert.That(result.Pseudo, Is.EqualTo(pseudo));
        Assert.IsNotNull(result.Units);
        Assert.That(result.Units.Count, Is.EqualTo(1));
    }

    [Test]
    public async Task CanCreatedUser()
    {
        var mockUserService = new Mock<IUserService>();
        mockUserService.Setup(service => service.CreateUserAsync(It.IsAny<UserDto>())).ReturnsAsync(new UserDto { Id = "47", Pseudo = "johny" });

        var controller = new UsersController(mockUserService.Object);

        // Act: Call the CreateUser method
        var result = await controller.CreateUser("47", new UserDto { Id = "47", Pseudo = "johny" });

        // Assert: Check if the result is successful
        var actionResult = (CreatedAtActionResult)(result); 
        Assert.That(((UserDto)actionResult.Value).Id, Is.EqualTo("47"));
    }

    [Test]
    public async Task CanRetrieveUserById()
    {
        // Arrange
        var systemServiceMock = new Mock<ISystemService>();
        systemServiceMock.Setup(x => x.GetAllSystems()).Returns(new List<SystemDto>
        {
            new SystemDto { Name = "System1" }
        });

        var userService = new UserService(systemServiceMock.Object);

        var user = new UserDto
        {
            Id = "47",
            Pseudo = "johny",
            Units = new List<UnitDto>
            {
                new UnitDto { Id = "unit1", Type = "scout", System = "System1" }
            }
        };

        await userService.CreateUserAsync(user); 
        var retrievedUser = userService.GetUserById("47");

        Assert.NotNull(retrievedUser);  
    }
}


