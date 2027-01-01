using Microsoft.AspNetCore.Mvc;

namespace ReportingService.Controllers
{
    // A small check that this service is running. It is safe to delete once real endpoints exist.
    [ApiController]
    [Route("api/reports/status")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok(new { service = "ReportingService", status = "running" });
    }
}
