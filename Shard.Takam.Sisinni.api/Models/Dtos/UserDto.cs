﻿namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class UserDto
{
    public string Id { get; private set; }
    public string Pseudo { get; private set; }
    public DateTime DateOfCreation { get; private set; }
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
    }
    
    
    public void InitializeUnits(SystemDto system)
     {
         if (system == null)
             throw new ArgumentNullException(nameof(system));
         
         _units.Clear(); 
         
         _units.Add(new UnitDto(Guid.NewGuid().ToString(), system.Name)); 
         _units.Add(new UnitDto(Guid.NewGuid().ToString(), system.Name, "builder"));
     }   
    
    public void AddBuilding(BuildingDto building)
    {
        if (building == null)
            throw new ArgumentNullException(nameof(building));
        _buildings.Add(building);
    }
}



