using Microsoft.AspNetCore.Mvc;

namespace IdentityService.Controllers
{
    // A small check that this service is running. It is safe to delete once real endpoints exist.
    [ApiController]
    [Route("api/identity/status")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok(new { service = "IdentityService", status = "running" });
    }
}
