namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class UserDto
{
    public string Id { get; private set; }
    public string Pseudo { get; private set; }
    public DateTime DateOfCreation { get; private set; }
    public Dictionary<string, int>? resourcesQuantity { get; private set; }
    
    private readonly List<UnitDto> _units = new();
    private readonly List<BuildingDto> _buildings = new();
    
    public IReadOnlyList<UnitDto> Units => _units.AsReadOnly();
    public IReadOnlyList<BuildingDto> Buildings => _buildings.AsReadOnly();

    
    public UserDto(string id, string pseudo)
    {
        if (string.IsNullOrEmpty(id))
            throw new ArgumentException("ID cannot be null or empty", nameof(id));

        if (string.IsNullOrEmpty(pseudo))
            throw new ArgumentException("Pseudo cannot be null or empty", nameof(pseudo));

        Id = id;
        Pseudo = pseudo;
        DateOfCreation = DateTime.UtcNow;
        resourcesQuantity = new Dictionary<string, int>
        {
            { "carbon", 20 },
            { "iron", 10 },
            { "gold", 0 },
            { "aluminium", 0 },
            { "titanium", 0 },
            { "water", 50 },
            { "oxygen", 50 }
        };
    }
    
    
    public void InitializeUnits(SystemDto system)
     {
         if (system == null)
             throw new ArgumentNullException(nameof(system));
         
         _units.Clear(); 
         
         _units.Add(new UnitDto(system.Name)); 
         _units.Add(new UnitDto(system.Name, null, "builder"));
     }   
    
    public List<BuildingDto> AvailableBuilding() => Buildings.Where(b => b.IsBuilt).ToList();
    public void AddBuilding(BuildingDto building)
    {
        if (building == null)
            throw new ArgumentNullException(nameof(building));
        _buildings.Add(building);
    }
    public void RemoveBuildingById(string buildingId)
    {
        if (string.IsNullOrEmpty(buildingId))
            throw new ArgumentException("Building ID cannot be null or empty", nameof(buildingId));
    
        var buildingToRemove = _buildings.FirstOrDefault(b => b.Id == buildingId);
        if (buildingToRemove != null)
        {
            _buildings.Remove(buildingToRemove);
        }
        else
        {
            throw new InvalidOperationException($"No building with ID '{buildingId}' found.");
        }
    }
    
    
    public void CollectResources(Dictionary<string, int> resourcesInventory)
    {
        foreach (var resource in resourcesInventory)
        {
            if (resourcesQuantity.ContainsKey(resource.Key))
            {
                resourcesQuantity[resource.Key] += resource.Value;
            }
            else
            {
                resourcesQuantity[resource.Key] = resource.Value;
            }
        }
    }
    
    public int GetResourceQuantity(string resourceType)
    {
        if (resourcesQuantity.ContainsKey(resourceType)) return resourcesQuantity[resourceType];
        
        throw new InvalidOperationException($"Resource {resourceType} does not exist.");
    }

    public void DeductResource(string resourceType, int amount)
    {
        if (!resourcesQuantity.ContainsKey(resourceType))
            throw new InvalidOperationException($"Resource {resourceType} does not exist.");
        
        if (resourcesQuantity[resourceType] < amount)
            throw new InvalidOperationException($"Not enough {resourceType} resources available.");
        

        resourcesQuantity[resourceType] -= amount;
    }
}

