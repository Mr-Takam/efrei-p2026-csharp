using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shard.Takam.Sisini.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Models;
namespace Shard.Takam.Sisinni.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]

    public class SystemsController : ControllerBase
    {
        private readonly ISystemService _systemService;

        // Le service est injecté via le constructeur
        public SystemsController(ISystemService systemService)
        {
            _systemService = systemService;
        }

        [HttpGet]
        public IActionResult GetAllSystems()
        {
            // Appel de la nouvelle méthode GetAllSystems pour récupérer tous les systèmes
            IEnumerable<SystemDto> systems = _systemService.GetAllSystems();

            // Vérification que des systèmes ont été retournés
            if (systems == null)
            {
                return NotFound(new ErrorResponse
                {
                    Type = "string",
                    Title = "string",
                    Status = 0,
                    Detail = "string",
                    Instance = "string",
                    AdditionalProp1 = "string",
                    AdditionalProp2 = "string",
                    AdditionalProp3 = "string"
                });
            }

            // Retourner la liste des systèmes avec le statut 200 OK
            return Ok(systems);
        }

        [HttpGet("{systemName}")]
        public IActionResult GetSystemByName(string systemName)
        {
            // Utilisation de la méthode existante pour obtenir un système par nom
            var system = _systemService.GetSystemByName(systemName);
            if (system == null)
            {
                return NotFound(new ErrorResponse
                {
                    Type = "string",
                    Title = "string",
                    Status = 0,
                    Detail = "string",
                    Instance = "string",
                    AdditionalProp1 = "string",
                    AdditionalProp2 = "string",
                    AdditionalProp3 = "string"
                });
            }
            return Ok(system);
        }

        [HttpGet("{systemName}/planets")]
        public IActionResult GetPlanetsBySystemName(string systemName)
        {
            var planets = _systemService.GetPlanetsBySystemName(systemName);
            if (planets == null)
            {
                return NotFound(new ErrorResponse
                {
                    Type = "string",
                    Title = "string",
                    Status = 0,
                    Detail = "string",
                    Instance = "string",
                    AdditionalProp1 = "string",
                    AdditionalProp2 = "string",
                    AdditionalProp3 = "string"
                });
            }
            return Ok(planets);
        }

        [HttpGet("{systemName}/planets/{planetName}")]
        public IActionResult GetPlanetByName(string systemName, string planetName)
        {
            var planet = _systemService.GetPlanetByName(systemName, planetName);
            if (planet == null)
            {
                return NotFound(new ErrorResponse
                {
                    Type = "string",
                    Title = "string",
                    Status = 0,
                    Detail = "string",
                    Instance = "string",
                    AdditionalProp1 = "string",
                    AdditionalProp2 = "string",
                    AdditionalProp3 = "string"
                });
            }
            return Ok(planet);
        }
    }
}
