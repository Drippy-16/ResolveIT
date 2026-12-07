using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]

public class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult GetStatus()
    {
        return Ok(new { application = "ResolveIT", version = "1.0", status = "Online" });
    }
}