using IdentityService.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.Tests;

public class StatusControllerTests
{
    [Fact]
    public void Get_ReturnsOk()
    {
        var result = new StatusController().Get();

        Assert.IsType<OkObjectResult>(result);
    }
}
