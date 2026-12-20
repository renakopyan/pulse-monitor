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
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var monitor = await _monitorService.GetByIdAsync(id, ct);
        if (monitor == null)
        {
            return NotFound("Такой мониторинг не найден");
        }
        return Ok(monitor);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMonitorRequest request, CancellationToken ct)
    {
        var newMonitor = await _monitorService.CreateAsync(request, ct);
        return CreatedAtAction(
            nameof(GetById), 
            new { id = newMonitor.Id }, 
            newMonitor);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateMonitorRequest request,  CancellationToken ct)
    {
        var updatedMonitor = await _monitorService.UpdateAsync(id, request, ct);
        return updatedMonitor is null ? NotFound() : Ok(updatedMonitor);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        return await _monitorService.DeleteAsync(id, ct)
            ? NoContent()
            : NotFound();
    }
}