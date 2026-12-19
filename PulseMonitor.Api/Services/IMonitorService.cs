using PulseMonitor.Api.Contracts.Requests;
using PulseMonitor.Api.Models;

namespace PulseMonitor.Api.Services;

public interface IMonitorService
{
    WebsiteMonitor[] GetAll();
    WebsiteMonitor? GetById(int id);
    WebsiteMonitor Create(CreateMonitorRequest request);
    WebsiteMonitor? Update(int id, UpdateMonitorRequest request);
    bool Delete(int id);
}