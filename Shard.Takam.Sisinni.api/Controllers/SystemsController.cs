using Microsoft.AspNetCore.Mvc;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Models;

namespace Shard.Takam.Sisinni.Api.Controllers;

[Route("[Controller]")]
[ApiController]

public class SystemsController : ControllerBase
{
    private readonly ISystemManagementService _systemManagementService;

    public SystemsController(ISystemManagementService systemService)
    {
        _systemManagementService = systemService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<SystemDto>> GetAllSystems() // peut-être retourner le distionnaire dans une version futur (pour avoir les données temps réelle de l'univers et non son état initial)
    {
        IEnumerable<SystemDto> systems = _systemManagementService.GetAllSystems();
        
        if (systems == null)
        {
            return NotFound(new ErrorResponse
            {
                Type = "ResourceNotFound",
                Title = "Planet Not Found",
                Status = 404,
                Detail = "No systems were found in the database.",
                Instance = HttpContext.Request.Path, // Instance de la requête en cours
                AdditionalProp1 = "Consider verifying the system and planet names.",
                AdditionalProp2 = "Ensure the system exists and has the specified planet.",
                AdditionalProp3 = "If the problem persists, contact support."
            });
        }
        return systems.ToList();
    }
    

    [HttpGet("{systemName}")]
    public ActionResult<SystemDto> GetSystemByName(string systemName)
    {

        var system = _systemManagementService.GetSystemByName(systemName);
        if (system == null)
        {
            return NotFound(new ErrorResponse
            {
                Type = "ResourceNotFound",
                Title = "Planet Not Found",
                Status = 404,
                Detail = $"The system '{systemName}' could not be found.",
                Instance = HttpContext.Request.Path, 
                AdditionalProp1 = "Consider verifying the system and planet names.",
                AdditionalProp2 = "Ensure the system exists and has the specified planet.",
                AdditionalProp3 = "If the problem persists, contact support."
            });
        }
        return system;
    }

    [HttpGet("{systemName}/planets")]
    public ActionResult<IEnumerable<PlanetDto>> GetPlanetsBySystemName(string systemName)
    {
        var planets = _systemManagementService.GetPlanetsBySystemName(systemName);
        if (planets == null)
        {
            return NotFound(new ErrorResponse
            {
                Type = "ResourceNotFound",
                Title = "Planet Not Found",
                Status = 404,
                Detail = $"No planets were found in the system '{systemName}'.",
                Instance = HttpContext.Request.Path, // Instance de la requête en cours
                AdditionalProp1 = "Consider verifying the system and planet names.",
                AdditionalProp2 = "Ensure the system exists and has the specified planet.",
                AdditionalProp3 = "If the problem persists, contact support."
            });
        }
        return planets.ToList();
    }

    [HttpGet("{systemName}/planets/{planetName}")]
    public ActionResult<PlanetDto> GetPlanetByName(string systemName, string planetName)
    {
        var planet = _systemManagementService.GetPlanetByName(systemName, planetName);
        if (planet == null)
        {
            return NotFound(new ErrorResponse
            {
                Type = "ResourceNotFound",
                Title = "Planet Not Found",
                Status = 404,
                Detail = $"The planet '{planetName}' in the system '{systemName}' could not be found.",
                Instance = HttpContext.Request.Path, 
                AdditionalProp1 = "Consider verifying the system and planet names.",
                AdditionalProp2 = "Ensure the system exists and has the specified planet.",
                AdditionalProp3 = "If the problem persists, contact support."
            });
        }
        return planet;
    }
}

