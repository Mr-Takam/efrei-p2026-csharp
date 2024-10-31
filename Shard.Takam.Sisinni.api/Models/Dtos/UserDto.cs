﻿namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class UserDto
{
    public string Id { get; private set; }
    public string Pseudo { get; private set; }
    public DateTime DateOfCreation { get; private set; }
    public Dictionary<string, int>? ResourcesQuantity { get; set; }
    
    private readonly List<UnitDto> _units = new();
    private readonly List<BuildingDto> _buildings = new();
    
    public IReadOnlyList<UnitDto> Units => _units.AsReadOnly();
    public IReadOnlyList<BuildingDto> Buildings => _buildings.AsReadOnly();

    
    public UserDto(string id = "defaultId", string pseudo = "defaultPseudo", Dictionary<string, int>? resourcesQuantity = null)
    {
        if (string.IsNullOrEmpty(id))
            throw new ArgumentException("ID cannot be null or empty", nameof(id));

        if (string.IsNullOrEmpty(pseudo))
            throw new ArgumentException("Pseudo cannot be null or empty", nameof(pseudo));

        Id = id;
        Pseudo = pseudo;
        DateOfCreation = DateTime.UtcNow;

        // Utilisation des ressources par défaut si resourcesQuantity est null
        ResourcesQuantity = resourcesQuantity ?? new Dictionary<string, int>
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
    public void AddUnit(UnitDto newUnit) {
        _units.Add(newUnit);
    }
    public void RemoveUnitById(string unitId)
    {
        var unitToRemove = _units.FirstOrDefault(unit => unit.Id == unitId);
        if (unitToRemove != null) {
            _units.Remove(unitToRemove);
        }
    }
    public void UpdateUnit(UnitDto updatedUnit)
    {
        if (string.IsNullOrEmpty(updatedUnit.Id))
            throw new ArgumentException("Unit ID cannot be null or empty", nameof(updatedUnit.Id));
        
        var existingUnit = _units.FirstOrDefault(unit => unit.Id == updatedUnit.Id);
    
        if (existingUnit == null)
        {
            throw new InvalidOperationException($"Unit with ID '{updatedUnit.Id}' not found.");
        }

        existingUnit.Health = updatedUnit.Health;
    }

    
    public void ApplyDamage(string unitId, int damage)
    {
        var existingUnit = _units.FirstOrDefault(unit => unit.Id == unitId);
        existingUnit.Health -= damage;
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
        var buildingToRemove = _buildings.FirstOrDefault(b => b.Id == buildingId);
        _buildings.Remove(buildingToRemove);
    }
    
    
    public void CollectResources(Dictionary<string, int> resourcesInventory)
    {
        foreach (var resource in resourcesInventory)
        {
            if (ResourcesQuantity.ContainsKey(resource.Key))
            {
                ResourcesQuantity[resource.Key] += resource.Value;
            }
            else
            {
                ResourcesQuantity[resource.Key] = resource.Value;
            }
        }
    }
    public int GetResourceQuantity(string resourceType)
    {
        if (ResourcesQuantity.ContainsKey(resourceType)) return ResourcesQuantity[resourceType];
        
        throw new InvalidOperationException($"Resource {resourceType} does not exist.");
    }
    public void DeductResource(string resourceType, int amount)
    {
        if (!ResourcesQuantity.ContainsKey(resourceType))
            throw new InvalidOperationException($"Resource {resourceType} does not exist.");
        
        if (ResourcesQuantity[resourceType] < amount)
            throw new InvalidOperationException($"Not enough {resourceType} resources available.");

        ResourcesQuantity[resourceType] -= amount;
    }
}



