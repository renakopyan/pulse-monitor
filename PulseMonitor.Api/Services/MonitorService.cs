using Microsoft.EntityFrameworkCore;
using PulseMonitor.Api.Contracts.Requests;
using PulseMonitor.Api.Data;
using PulseMonitor.Api.Models;

namespace PulseMonitor.Api.Services;

public class MonitorService : IMonitorService
{
    private readonly AppDbContext _appDbContext;
    private readonly List<WebsiteMonitor> _monitors;
    private int _nextId;
    private readonly object _sync = new();

    public MonitorService(List<WebsiteMonitor> monitors,  AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
        _monitors = monitors;
        _nextId = monitors.Count == 0
            ? 1
            : monitors.Max(m => m.Id) + 1;
    }

    public WebsiteMonitor Create(CreateMonitorRequest request)
    {
        lock (_sync)
        {
            var newMonitor = new WebsiteMonitor
            {
                Name = request.Name,
                Url = request.Url,
                IntervalSeconds = request.IntervalSeconds,
                Id = _nextId++,
            };
            
            _monitors.Add(newMonitor);

            return newMonitor;
        }
    }

    public async Task<WebsiteMonitor?[]> GetAllAsync(CancellationToken ct)
    {
        return await _appDbContext.Monitors
            .AsNoTracking()
            .OrderBy(m => m.Id)
            .ToArrayAsync(ct);
    }

    public WebsiteMonitor? GetById(int id)
    {
        lock (_sync)
        {
            return _monitors.Find(m => m.Id == id);
        }
    }

    public WebsiteMonitor? Update(int id, UpdateMonitorRequest request)
    {
        lock (_sync)
        {
            var monitorIdx =  _monitors.FindIndex(m => m.Id == id);

            if (monitorIdx == -1)
            {
                return null;
            }
            
            var newMonitor = new WebsiteMonitor
            {
                Id = _monitors[monitorIdx].Id,
                CreatedAt = _monitors[monitorIdx].CreatedAt,
                Name = request.Name,
                Url = request.Url,
                IntervalSeconds = request.IntervalSeconds,
                IsActive = request.IsActive,
            };
            
            _monitors[monitorIdx] = newMonitor;
            return newMonitor;
        }
    }

    public bool Delete(int id)
    {
        lock (_sync)
        {
            var monitor = _monitors.Find(m => m.Id == id);
            return monitor is not null && _monitors.Remove(monitor);
        }
    }
}