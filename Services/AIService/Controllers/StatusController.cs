using Microsoft.AspNetCore.Mvc;

namespace AIService.Controllers
{
    // A small check that this service is running. It is safe to delete once real endpoints exist.
    [ApiController]
    [Route("api/ai/status")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok(new { service = "AIService", status = "running" });
    }
}
