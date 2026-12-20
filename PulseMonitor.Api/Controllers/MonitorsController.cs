using PulseMonitor.Api.Models;
using Microsoft.AspNetCore.Mvc;
using PulseMonitor.Api.Contracts.Requests;
using PulseMonitor.Api.Services;

namespace PulseMonitor.Api.Controllers;

[ApiController]
[Route("monitors")]
public class MonitorsController : ControllerBase
{
    private readonly IMonitorService _monitorService;

    public MonitorsController(IMonitorService monitorService)
    {
        _monitorService = monitorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var monitors = await _monitorService.GetAllAsync(ct);
        return Ok(monitors);
    }
 
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var monitor = _monitorService.GetById(id);
        if (monitor == null)
        {
            return NotFound("Такой мониторинг не найден");
        }
        return Ok(monitor);
    }

    [HttpPost]
    public IActionResult Create(CreateMonitorRequest request)
    {
        var newMonitor = _monitorService.Create(request);
        return CreatedAtAction(
            nameof(GetById), 
            new { id = newMonitor.Id }, 
            newMonitor);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateMonitorRequest request)
    {
        var updatedMonitor = _monitorService.Update(id, request);
        return updatedMonitor is null ? NotFound() : Ok(updatedMonitor);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return _monitorService.Delete(id)
            ? NoContent()
            : NotFound();
    }
}