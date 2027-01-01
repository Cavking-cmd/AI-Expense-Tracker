using Microsoft.AspNetCore.Mvc;

namespace NotificationService.Controllers
{
    // A small check that this service is running. It is safe to delete once real endpoints exist.
    [ApiController]
    [Route("api/notifications/status")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok(new { service = "NotificationService", status = "running" });
    }
}
