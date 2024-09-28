using System.Text.Json.Serialization;
using Shard.Shared.Core;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class PlanetDto
{
    public string Name { get; init; }  
    public int Size { get; init; }
    
    [JsonIgnore]
    public Dictionary<string, int> ResourceQuantity { get; private set; }
    private static readonly List<string> resourcesByRarity = new List<string> { "titanium", "gold", "aluminium", "iron", "carbon" };
    
    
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
        if (resourceCategory.Equals("gaseous"))
        {
            return !ResourceQuantity.ContainsKey("oxygen") || ResourceQuantity["oxygen"] == 0;
        }
        if (resourceCategory.Equals("liquid"))
        {
            return !ResourceQuantity.ContainsKey("water") || ResourceQuantity["water"] == 0;
        }
        if (resourceCategory.Equals("solid"))
        {
            return ResourceQuantity
                .Where(kvp => resourcesByRarity.Contains(kvp.Key.ToLower()))
                .All(kvp => kvp.Value == 0); 
        }
        return true; 
    }
    public string GetSolidResource()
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
    public int SafeConsume(string? selectedResource, int amount)
    {
        int quantityAvailable = 0;
        
        if (selectedResource != null && ResourceQuantity.ContainsKey(selectedResource)) 
        {
            int availableResource = ResourceQuantity[selectedResource];
            quantityAvailable = Math.Min(availableResource, amount);
            ResourceQuantity[selectedResource] = availableResource - quantityAvailable;
        }

        return quantityAvailable;
    }
}
