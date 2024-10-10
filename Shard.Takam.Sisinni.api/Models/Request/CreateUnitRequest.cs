namespace Shard.Takam.Sisinni.Api.Models.Request;

public class CreateUnitRequest
{
    public string Id { get; private set; } 
    public string Type { get; private set; }
    public string System { get; set; }
    public string? Planet { get; private set; }
    public string? DestinationSystem { get; set; }
    public string? DestinationPlanet { get; set; }   
    public DateTime? estimatedTimeOfArrival { get; private set; }
    public int Health { get; set; } = 20;
    
    public CreateUnitRequest(string id, string system, string planet, string destinationSystem, string destinationPlanet, string type = "scout")
    {
        Id = id;
        System = system ?? throw new ArgumentNullException(nameof(system));
        Planet = planet;
        Type = type;
        DestinationSystem = destinationSystem;
        DestinationPlanet = destinationPlanet;
    }
}