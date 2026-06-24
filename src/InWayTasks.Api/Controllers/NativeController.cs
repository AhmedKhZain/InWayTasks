using Microsoft.AspNetCore.Mvc;

namespace InWayTasks.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class NativeController : ControllerBase
{

    public async Task<IActionResult> Get()
    {
        return Ok(new { str = "" });
    }
}
