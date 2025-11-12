namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class UnitLocationDto
{
    public string System { get; private set; }
    public string? Planet { get; private set; }
    public IReadOnlyDictionary<string, int>? ResourcesQuantity { get; private set; }

    public UnitLocationDto(string system, string? planet = null, Dictionary<string, int>? resourcesQuantity = null)
    {
        System = system ?? throw new ArgumentNullException(nameof(system));
        Planet = planet;
        ResourcesQuantity = resourcesQuantity == null ? null : new Dictionary<string, int>(resourcesQuantity);
    }
    
    public void UpdateResources(Dictionary<string, int> newResources)
    {
        if (newResources == null) throw new ArgumentNullException(nameof(newResources));

        ResourcesQuantity = new Dictionary<string, int>(newResources);
    }
    
    public void ChangeLocation(string newSystem, string? newPlanet = null)
    {
        System = newSystem ?? throw new ArgumentNullException(nameof(newSystem));
        Planet = newPlanet;
    }
}

