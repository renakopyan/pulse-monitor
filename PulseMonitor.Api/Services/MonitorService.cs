using Microsoft.EntityFrameworkCore;
using PulseMonitor.Api.Contracts.Requests;
using PulseMonitor.Api.Data;
using PulseMonitor.Api.Models;

namespace PulseMonitor.Api.Services;

public class MonitorService : IMonitorService
{
    private readonly AppDbContext _appDbContext;

    public MonitorService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<WebsiteMonitor> CreateAsync(CreateMonitorRequest request, CancellationToken ct)
    {
        var newMonitor = new WebsiteMonitor
        {
            Name = request.Name,
            Url = request.Url,
            IntervalSeconds = request.IntervalSeconds,
        };
        
        _appDbContext.Monitors.Add(newMonitor);
        await _appDbContext.SaveChangesAsync(ct);
        return newMonitor;
    }

    public async Task<WebsiteMonitor[]> GetAllAsync(CancellationToken ct)
    {
        return await _appDbContext.Monitors
            .AsNoTracking()
            .OrderBy(m => m.Id)
            .ToArrayAsync(ct);
    }

    public async Task<WebsiteMonitor?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _appDbContext.Monitors
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }

    public async Task<WebsiteMonitor?> UpdateAsync(int id, UpdateMonitorRequest request, CancellationToken ct)
    {
        var monitor = await _appDbContext.Monitors
            .FirstOrDefaultAsync(m => m.Id == id, ct);

        if (monitor is null)
        {
            return null;
        }
        
        monitor.Name = request.Name;
        monitor.Url = request.Url;
        monitor.IntervalSeconds = request.IntervalSeconds;
        monitor.IsActive = request.IsActive;
        
        await _appDbContext.SaveChangesAsync(ct);
        
        return monitor;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var monitor = await _appDbContext.Monitors
            .FirstOrDefaultAsync(m => m.Id == id, ct);

        if (monitor is null)
        {
            return false;
        }
        
        _appDbContext.Monitors.Remove(monitor);
        await _appDbContext.SaveChangesAsync(ct);
        
        return true;
    }
}