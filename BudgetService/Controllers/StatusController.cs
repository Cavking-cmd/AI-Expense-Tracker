using Microsoft.AspNetCore.Mvc;

namespace BudgetService.Controllers
{
    // A small check that this service is running. It is safe to delete once real endpoints exist.
    [ApiController]
    [Route("api/budgets/status")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok(new { service = "BudgetService", status = "running" });
    }
}
