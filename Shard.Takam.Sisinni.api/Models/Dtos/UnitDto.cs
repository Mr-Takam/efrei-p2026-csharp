using Microsoft.VisualBasic.CompilerServices;
using Shard.Takam.Sisinni.Api.Models.Request;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class UnitDto
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string Type { get; private set; } = "scout";
    public string System { get; set; }
    public string? Planet { get; private set; }
    public string? DestinationSystem { get; set; }
    public string? DestinationPlanet { get; set; } /* je ne peux pas restreindre l'accessibilité des "set" a cause du test
                                                    * "AskingCurrentLocationsOfBuilderDoesNotReturnDetails" - ligne 62 ???? et d'autre également
                                                    */    
    public DateTime? estimatedTimeOfArrival { get; private set; }
    public int Health { get; set; }
    
    
    public UnitDto(string system, string planet = null, string type = "scout")
    {
        Id = string.IsNullOrEmpty(Id) ? Guid.NewGuid().ToString() : Id;
        System = system ?? throw new ArgumentNullException(nameof(system));
        Planet = planet;
        Type = string.IsNullOrEmpty(type) ? "scout" : type;
        Health = 20;
    }
    
    public UnitDto(CreateUnitRequest unitRequest)
        : this(unitRequest.System, unitRequest.Planet, unitRequest.Type) 
    {
        Id = string.IsNullOrEmpty(unitRequest.Id) ? Guid.NewGuid().ToString() : unitRequest.Id;
        DestinationPlanet = unitRequest.DestinationPlanet ?? Planet;
        DestinationSystem = unitRequest.DestinationSystem ?? System;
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
}

