namespace PulseMonitor.Api.Contracts.Requests;

public class UpdateMonitorRequest : MonitorRequest
{
    public required override int IntervalSeconds { get; set; }
    public required bool IsActive { get; set; }
}