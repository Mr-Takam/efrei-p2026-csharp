using System.Text.Json.Serialization;
using Shard.Shared.Core;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class PlanetDto
{
    public string Name { get; init; }  
    public int Size { get; init; }
    [JsonIgnore]
    public Dictionary<string, int> ResourceQuantity { get; private set; }
    
    private static readonly List<string> resourcesByRarity = new List<string> { "titane", "or", "aluminium", "fer", "carbone" };
    
    
    public PlanetDto(string name, int size, IReadOnlyDictionary<ResourceKind, int> resourceQuantity)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("Planet name cannot be null or empty", nameof(name));
        
        if (size <= 0)
            throw new ArgumentException("Planet size must be a positive number", nameof(size));

        Name = name;
        Size = size;
        ResourceQuantity = resourceQuantity.ToDictionary(
            kvp => kvp.Key.ToString().ToLower(),   
            kvp => kvp.Value);
    }
    
    public bool ResourcesDepleted(string resourceCategory)
    {
        if (resourceCategory.Equals("gazeux"))
        {
            return !ResourceQuantity.ContainsKey("oxygène") || ResourceQuantity["oxygène"] == 0;
        }
        if (resourceCategory.Equals("liquide"))
        {
            return !ResourceQuantity.ContainsKey("eau") || ResourceQuantity["eau"] == 0;
        }
        if (resourceCategory.Equals("solide"))
        {
            return ResourceQuantity
                .Where(kvp => resourcesByRarity.Contains(kvp.Key.ToLower()))
                .All(kvp => kvp.Value == 0); 
        }
        return true; 
    }
    public string ConsumeResource(string resourceCategory)
    {
        string? selectedResource = null;
        
        if (resourceCategory.Equals("gazeux"))
            selectedResource = "oxygène";
        
        else if (resourceCategory.Equals("liquide"))
            selectedResource = "eau";
        
        else if (resourceCategory.Equals("solide"))
            selectedResource = SelectSolidResource();
        

        if (selectedResource != null && ResourceQuantity.ContainsKey(selectedResource) && ResourceQuantity[selectedResource] > 0)
            ResourceQuantity[selectedResource]--;

        return selectedResource;
    }
    
    
    private string SelectSolidResource()
    {
        var availableSolidResources = ResourceQuantity
            .Where(kvp => resourcesByRarity.Contains(kvp.Key.ToLower()) && kvp.Value > 0)
            .OrderByDescending(kvp => kvp.Value) // Priorité à la plus grande quantité
            .ToList();

        if (availableSolidResources.Count == 0)
            return null;

        var maxQuantity = availableSolidResources.First().Value;
        var equalMaxResources = availableSolidResources.Where(r => r.Value == maxQuantity).Select(r => r.Key).ToList();

        if (equalMaxResources.Count > 1)
        {
            return resourcesByRarity.FirstOrDefault(solid => equalMaxResources.Contains(solid));
        }

        return equalMaxResources.First();
    }
}
