using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AI.GKAssistant.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("AI GK Assistant API is running successfully.");
        }
    }
}
