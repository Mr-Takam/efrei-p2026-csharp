using Moq;
using Shard.Takam.Sisini.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Controllers;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services.Implementations;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using System.Net.Http.Json;

namespace Shard.Takam.Sisinni.UnitTests.Tests;

[TestFixture]
public class UnitServiceTests
{
    private UnitService _unitService;
    private UserService _userService;
    private SystemService _systemService;

    [SetUp]
    public void SetUp()
    {
        var sectorService = new SectorService("test-seed"); 
        var sectorSpecification = sectorService.GenerateSector();
        _systemService = new SystemService(sectorSpecification);

        _userService = new UserService(_systemService);
        _unitService = new UnitService(_userService, new MapGenerator(new MapGeneratorOptions { Seed = "test-seed" }));
    }

    [Test]
    public async Task MoveScoutToOtherSystem_ShouldUpdateSystem()
    {
        var userId = "test-user-id";
        var pseudo = "TestUser";

        var user = await _userService.CreateUserAsync(userId, pseudo);
        Assert.NotNull(user, "User should not be null");
        var unit = user.Units.FirstOrDefault(u => u.Type == "scout");
        Assert.NotNull(unit, "Scout unit should not be null");

        var allSystems = _systemService.GetAllSystems().ToList();
        var destinationSystem = allSystems.FirstOrDefault(s => s.Name != unit.System);
        Assert.NotNull(destinationSystem, "Destination system should not be null");

        var locationDto = new UnitLocationDto
        {
            System = destinationSystem.Name,
            Planet = null 
        };
        var result = await _unitService.UpdateUnitLocationAsync(userId, unit.Id, locationDto);

        Assert.IsTrue(result, "The unit should have been successfully moved");

        var updatedUnit = await _unitService.GetUnitForUserAsync(userId, unit.Id);
        Assert.NotNull(updatedUnit, "Updated unit should not be null");
        Assert.That(updatedUnit.System, Is.EqualTo(destinationSystem.Name), "The unit's system should have been updated to the new system");
    }
}