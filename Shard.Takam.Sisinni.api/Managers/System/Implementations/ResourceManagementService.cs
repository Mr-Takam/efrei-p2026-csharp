using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;

namespace Shard.Takam.Sisinni.Api.Managers.System.Implementations;

public class ResourceManagementService : IResourceManagementService
{
    public void ConsumePlanetResource(BuildingDto building, PlanetDto planet, ref Dictionary<string, int> resourcesInventory)
    {
        int elapsedTime = building.GetElapsedTime();
        
        if (elapsedTime < 1 || planet.ResourcesDepleted(building.ResourceCategory))
            return; 
        
        var resource  = ConsumedResource(planet, building.ResourceCategory, elapsedTime);
        UpdateResourceInventory(ref resourcesInventory, resource.selected, resource.quantity);
        building.UpdateLastCollect(resource.quantity);
    }

    private (string selected, int quantity) ConsumedResource(PlanetDto planet, string resourceCategory, int amount)
    {
        string selectedResource = "";
        int quantity = 0;

        switch (resourceCategory)
        {
            case "gaseous":
                selectedResource = "oxygen";
                quantity = planet.SafeConsume(selectedResource, amount); 
                break;
            case "liquid":
                selectedResource = "water";
                quantity = planet.SafeConsume(selectedResource, amount); 
                break;
            case "solid":
                selectedResource = planet.GetSolidResource(); 
                quantity = planet.SafeConsume(selectedResource, amount); 
                break;
        }
        return (selectedResource, quantity); 
    }

    private void UpdateResourceInventory(ref Dictionary<string, int> resourcesInventory, string selectedResource, int amount)
    {
        if (resourcesInventory.ContainsKey(selectedResource)) {
            resourcesInventory[selectedResource] += amount; 
        }
        else {
            resourcesInventory.Add(selectedResource, amount); 
        }
    }
}
