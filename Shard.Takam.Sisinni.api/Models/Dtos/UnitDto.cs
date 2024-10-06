namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class UnitDto
{
    public string Id { get; private set; }
    public string Type { get; private set; } = "scout";
    public string System { get; set; }
    public string? Planet { get; private set; }
    public string? DestinationSystem { get; set; }
    public string? DestinationPlanet { get; set; } /* je ne peux pas restreindre l'accessibilité des "set" a cause du test
                                                    * "AskingCurrentLocationsOfBuilderDoesNotReturnDetails" - ligne 62 ???? et d'autre également
                                                    */    
    public DateTime? estimatedTimeOfArrival { get; private set; }

    
    public UnitDto(string id, string system, string type = "scout")
    {
        Id = id;
        System = system ?? throw new ArgumentNullException(nameof(system));
        Type = string.IsNullOrEmpty(type) ? "scout" : type;
    }
    
    public bool IsInTransit() => DestinationSystem != null;
    
    public void SetDestination(string? destinationSystem, string? destinationPlanet, DateTime? estimatedArrival)
    {
        DestinationSystem = destinationSystem;
        DestinationPlanet = destinationPlanet;
        estimatedTimeOfArrival = estimatedArrival;
    }
    
    public void EnterNewSystem()
    {
        if (DestinationSystem == null) throw new InvalidOperationException("No destination system set.");
        
        System = DestinationSystem;
        DestinationSystem = null;
    }
    
    public void LandOnPlanet()
    {
        Planet = DestinationPlanet;
        DestinationPlanet = null;
    }
    public void ReachDestinationSystem()
    {
        System = DestinationSystem;
        DestinationSystem = null;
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

