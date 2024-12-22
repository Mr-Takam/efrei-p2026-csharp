using Microsoft.Extensions.Caching.Memory;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Shared.Core;
using Shard.Takam.Sisini.Api.Services.Interfaces;
namespace Shard.Takam.Sisinni.Api.Services.Implementations;

public class SystemService : ISystemService
{
    private readonly SectorSpecification _sectorSpecification;
    private readonly IMemoryCache _memoryCache;
    private const string UniversCacheKey = "UniversCacheKey";

    public SystemService(SectorSpecification sectorSpecification, IMemoryCache memoryCache)
    {
        _sectorSpecification = sectorSpecification ?? throw new ArgumentNullException(nameof(sectorSpecification));
        _memoryCache = memoryCache;
    }
    
    //crée un service destiner a la gestion des ressource car le service a trop de reponsibilité mais la flemme a la v5
    //+ voir a optimiser le code également (v5 ajouter : SystemManagementService/SystemManager
    
    public void ConsumePlanetResource(BuildingDto building, ref Dictionary<string, int> resourcesInventory)
    {
        var planet = GetPlanetByName(building.System, building.Planet);
        int elapsedTime = building.GetElapsedTime(); //overflow pour le nombre de minutes au dela de 995 (environs 16h30 --> créer une fonction qui décomposer et sommes les minutes)
                                            //Ojd pas grv car occune ressource n'atteint ces quantité mais attention
        
        if(elapsedTime < 1 || planet.ResourcesDepleted(building.ResourceCategory))
            return; 
        
        var resource  = ConsumedResource(planet, building.ResourceCategory, elapsedTime);
        UpdateResourceInventory(ref resourcesInventory, resource.selected, resource.quantity);
        UpdateUnivers(building, resource.selected, resource.quantity);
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

    private void UpdateUnivers(BuildingDto building, string resourceSelected, int resourceQuantity)
    {
        var univers = GetUniversFromCache().ToList();
        var systemIndex = univers.FindIndex(s => s.Name == building.System);
        var planetIndex = univers.ElementAt(systemIndex).Planets.ToList().FindIndex(p => p.Name == building.Planet);
        
        var planet = univers[systemIndex].Planets[planetIndex];
        planet.ResourceQuantity[resourceSelected] -= resourceQuantity;
        
        UpdateUniversInCache(univers);
    }
    
    public IEnumerable<SystemDto> GetAllSystems()
    {
        return _sectorSpecification?.Systems?.Select(ConvertToSystemDto) ?? new List<SystemDto>();
    }
    public IEnumerable<PlanetDto> GetPlanetsBySystemName(string systemName)
    {
        if (string.IsNullOrEmpty(systemName))
            throw new ArgumentException("System name cannot be null or empty", nameof(systemName));
        var univers = GetUniversFromCache();
        var system = univers.FirstOrDefault(s => s.Name == systemName);
    
        if (system == null)
            throw new KeyNotFoundException($"System '{systemName}' not found");

        return system.Planets;
    }
    public SystemDto? GetSystemByName(string systemName)
    {
        if (string.IsNullOrEmpty(systemName))
            throw new ArgumentException("System name cannot be null or empty", nameof(systemName));

        var univers = GetUniversFromCache();
        var system = univers.FirstOrDefault(s => s.Name == systemName);

        return system; // Si non trouvé, il retourne null
    }
    public PlanetDto? GetPlanetByName(string systemName, string planetName)
    {
        if (string.IsNullOrEmpty(systemName) || string.IsNullOrEmpty(planetName))
            throw new ArgumentException("System or Planet name cannot be null or empty");

        var univers = GetUniversFromCache();
        
        var system = univers.FirstOrDefault(s => s.Name == systemName);
        if (system == null)
            return null; // Système non trouvé

        var planet = system.Planets.FirstOrDefault(p => p.Name == planetName);
    
        return planet; // Si non trouvé, retourne null
    }
    public Dictionary<string, int>? GetResourcesByPlanetName(string systemName, string planetName)
            {
                var planet = GetPlanetByName(systemName, planetName);
                return planet.ResourceQuantity;
            }
    
    
    public SystemDto ConvertToSystemDto(SystemSpecification system)
    {
        if (system == null) throw new ArgumentNullException(nameof(system));

        return new SystemDto(system.Name, ConvertToPlanetDtos(system.Planets));
    }
    private List<PlanetDto> ConvertToPlanetDtos(IEnumerable<PlanetSpecification> planets)
    {
        return planets?.Select(planet => new PlanetDto(planet.Name, planet.Size, planet.ResourceQuantity)).ToList() ?? new List<PlanetDto>();
    }
    
    private void UpdateUniversInCache(IEnumerable<SystemDto> updatedUnivers)
    {
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
            SlidingExpiration = TimeSpan.FromMinutes(30)
        };
        _memoryCache.Set(UniversCacheKey, updatedUnivers, cacheOptions);
    }
    public IEnumerable<SystemDto> GetUniversFromCache()
    {
        if (!_memoryCache.TryGetValue(UniversCacheKey, out IEnumerable<SystemDto> univers))
        {
            univers = LoadUnivers(); 

            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1), // Expiration du cache après 1 heure
                SlidingExpiration = TimeSpan.FromMinutes(30) // Expiration glissante si pas accédé depuis 30 minutes
            };

            _memoryCache.Set(UniversCacheKey, univers, cacheOptions);
        }
        return univers;
    }
    private IEnumerable<SystemDto> LoadUnivers()
    {
        return GetAllSystems();
    }
}

