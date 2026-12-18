using PulseMonitor.Api.Contracts.Requests;
using PulseMonitor.Api.Models;

namespace PulseMonitor.Api.Services;

public class MonitorService
{
    private readonly List<WebsiteMonitor> _monitors;
    private int _nextId;

    public MonitorService(List<WebsiteMonitor> monitors)
    {
        _monitors = monitors;
        _nextId = monitors.Count == 0
            ? 1
            : monitors.Max(m => m.Id) + 1;
    }

    public WebsiteMonitor Create(CreateMonitorRequest request)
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