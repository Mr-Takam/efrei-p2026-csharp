namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class UnitLocationDto
{
    public string System { get; set; }
    public string? Planet { get; set; }
    public IReadOnlyDictionary<string, int>? ResourcesQuantity { get; set; }

    public UnitLocationDto(string system, string? planet = null, Dictionary<string, int>? resourcesQuantity = null)
    {
        System = system ?? throw new ArgumentNullException(nameof(system));
        Planet = planet;
        ResourcesQuantity = resourcesQuantity == null ? null : new Dictionary<string, int>(resourcesQuantity);
    }
    
    public UnitLocationDto(){}
}


