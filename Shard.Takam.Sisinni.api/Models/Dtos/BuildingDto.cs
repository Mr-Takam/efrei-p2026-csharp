using System.Text.Json.Serialization;
using Shard.Shared.Core;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class BuildingDto
{
    private readonly IClock _clock; // Utilisation d'une interface pour obtenir l'heure actuelle
    
    
    public string? Id { get; private set; } 
    public string Type { get; set; } = "mine";
    public string? ResourceCategory { get; set; }
    public string? System { get; private set; }
    public string? Planet { get; private set; }
    public DateTime? EstimatedBuildTime { get; set; }
    public bool IsBuilt => EstimatedBuildTime == null || EstimatedBuildTime <= _clock.Now;

    [JsonIgnore]
    private DateTime? LastCollect { get; set; }
    

    public BuildingDto(string id, string type, string resourceCategory, string system, string planet, DateTime estimatedBuildTime, IClock clock)
    {
        Id = id;
        Type = type;
        ResourceCategory = resourceCategory;
        System = system;
        Planet = planet;
        EstimatedBuildTime = estimatedBuildTime;
        LastCollect = estimatedBuildTime;
        _clock = clock;
    }

    public int GetElapsedTime()
    {
        return (int)(_clock.Now - LastCollect.Value).TotalMinutes;
    }
    
    public void UpdateLastCollect(int quantity)
    {
        LastCollect = LastCollect.Value.AddMinutes(quantity);
    }

    public void UpdateEstimateBuildTime()
    {
        EstimatedBuildTime = IsBuilt ? null : EstimatedBuildTime;
    }
}

