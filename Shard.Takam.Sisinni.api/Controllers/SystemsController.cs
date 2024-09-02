using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Shard.Takam.Sisinni.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SystemsController : ControllerBase
    {
        [HttpGet]
        public string GetSystems()
        {
            return "bouuuuh";
        }
        
    }
}
