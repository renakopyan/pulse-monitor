using PulseMonitor.Api.Models;
using Microsoft.AspNetCore.Mvc;
using PulseMonitor.Api.Contracts.Requests;
using PulseMonitor.Api.Services;

namespace PulseMonitor.Api.Controllers;

[ApiController]
[Route("monitors")]
public class MonitorsController : ControllerBase
{
    private readonly List<WebsiteMonitor>  _monitors;
    private readonly MonitorService _monitorService;

    public MonitorsController(List<WebsiteMonitor> monitors, MonitorService monitorService)
    {
        _monitors = monitors;
        _monitorService = monitorService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_monitors);
    }
 
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var monitor = _monitors.Find(m => m.Id == id);
        if (monitor == null)
        {
            return NotFound("Такой мониторинг не найден");
        }
        return Ok(monitor);
    }

    [HttpPost]
    public IActionResult Create(CreateMonitorRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Название обязательное!");
        }

        if (string.IsNullOrWhiteSpace(request.Url))
        {
            return BadRequest("Ссылка обязательна!");
        }

        if (request.IntervalSeconds < 10 || request.IntervalSeconds > 3600)
        {
            return BadRequest();
        }
    
        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var uri))
        {
            return BadRequest("Некорректный URL");
        }

        if (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
        {
            return BadRequest("Поддерживаются только HTTP и HTTPS");
        }
        
        var newMonitor = _monitorService.Create(request);
        return CreatedAtAction(
            nameof(GetById), 
            new { id = newMonitor.Id }, 
            newMonitor);
    }
}