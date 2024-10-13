using Microsoft.VisualBasic.CompilerServices;
using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Models.Request;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class UnitDto
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string Type { get; private set; } = "scout";
    public string System { get; set; }
    public string? Planet { get; private set; }
    public string? DestinationSystem { get; set; }
    public string? DestinationPlanet { get; set; } 
    public DateTime? estimatedTimeOfArrival { get; private set; }
    public int Health { get; set; }
    
    
    public UnitDto(string system, string planet = null, string type = "scout")
    {
        Id = string.IsNullOrEmpty(Id) ? Guid.NewGuid().ToString() : Id;
        System = system ?? throw new ArgumentNullException(nameof(system));
        Planet = planet;
        Type = string.IsNullOrEmpty(type) ? "scout" : type;
    }
    
    public UnitDto(CreateUnitRequest unitRequest, bool isAdmin = false)
        : this(unitRequest.System, unitRequest.Planet, unitRequest.Type) 
    {
        Id = string.IsNullOrEmpty(unitRequest.Id) ? Guid.NewGuid().ToString() : unitRequest.Id;
        if (isAdmin) {
            DestinationPlanet = Planet;
        }
        else {
            DestinationPlanet = unitRequest.DestinationPlanet;
        }//crée une méthode
        DestinationSystem = unitRequest.DestinationSystem ?? System;
    }
    
    public static UnitDto CreateUnit(CreateUnitRequest unitRequest, IClock clock = null, bool isAdmin = false)
    {
        switch (unitRequest.Type)
        {
            case "fighter":
                return new Fighter(unitRequest, clock);
            case "cruiser":
                return new Cruiser(unitRequest, clock);
            case "bomber":
                return new Bomber(unitRequest, clock);
            default:
                return new UnitDto(unitRequest, isAdmin); 
        }
    }
    
    public bool IsInTransit() => DestinationSystem != null;
    
    public void SetDestination(string? destinationSystem, string? destinationPlanet, DateTime? estimatedArrival)
    {
        if (destinationSystem != null)
        {
            DestinationSystem = destinationSystem;
        }
        DestinationPlanet = destinationPlanet;
        estimatedTimeOfArrival = estimatedArrival;
    }
    
    public void LandOnPlanet()
    {
        Planet = DestinationPlanet;
        DestinationPlanet = null;
    }
    public void ReachDestinationSystem()
    {
        System = DestinationSystem;
    }
    public void ChangeSystem(string newSystem)
    {
        if (string.IsNullOrEmpty(newSystem))
            throw new ArgumentException("New system cannot be null or empty", nameof(newSystem));

        System = newSystem;
    }

    public void ChangePlanet(string? newPlanet)
    {
        Planet = newPlanet;
    }

    public int GetHealth()
    {
        return Health;
    }
}

