using PulseMonitor.Api.Contracts.Requests;
using PulseMonitor.Api.Models;

namespace PulseMonitor.Api.Services;

public interface IMonitorService
{
    Task<WebsiteMonitor[]> GetAllAsync(CancellationToken ct);
    WebsiteMonitor? GetById(int id);
    WebsiteMonitor Create(CreateMonitorRequest request);
    WebsiteMonitor? Update(int id, UpdateMonitorRequest request);
    bool Delete(int id);
}