using Microsoft.AspNetCore.Mvc;

namespace BankIntegrationService.Controllers
{
    // A small check that this service is running. It is safe to delete once real endpoints exist.
    [ApiController]
    [Route("api/bank-connections/status")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok(new { service = "BankIntegrationService", status = "running" });
    }
}
