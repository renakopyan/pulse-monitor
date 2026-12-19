namespace PulseMonitor.Api.Contracts.Requests;

public class CreateMonitorRequest : MonitorRequest
{
    public override int IntervalSeconds { get; set; } = 60;
}