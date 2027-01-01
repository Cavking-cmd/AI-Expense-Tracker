using TransactionService.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace TransactionService.Tests;

public class StatusControllerTests
{
    [Fact]
    public void Get_ReturnsOk()
    {
        var result = new StatusController().Get();

        Assert.IsType<OkObjectResult>(result);
    }
}
