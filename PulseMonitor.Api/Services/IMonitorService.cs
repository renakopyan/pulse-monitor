using PulseMonitor.Api.Contracts.Requests;
using PulseMonitor.Api.Models;

namespace PulseMonitor.Api.Services;

public interface IMonitorService
{
    Task<WebsiteMonitor[]> GetAllAsync(CancellationToken ct);
    Task<WebsiteMonitor?> GetByIdAsync(int id, CancellationToken ct);
    Task<WebsiteMonitor> CreateAsync(CreateMonitorRequest request, CancellationToken ct);
    Task<WebsiteMonitor?> UpdateAsync(int id, UpdateMonitorRequest request, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}