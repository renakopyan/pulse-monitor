using Microsoft.AspNetCore.Mvc;

namespace PulseMonitor.Api.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHealth()
    {
        return Content("Healthy");
    }

    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        var info = new
        {
            Application = "PulseMonitor",
            Version = "1.0.0",
            Status = "Healthy"
        };
        
        return Ok(info);
    }
}