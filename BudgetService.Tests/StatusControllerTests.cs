using BudgetService.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace BudgetService.Tests;

public class StatusControllerTests
{
    [Fact]
    public void Get_ReturnsOk()
    {
        var result = new StatusController().Get();

        Assert.IsType<OkObjectResult>(result);
    }
}
