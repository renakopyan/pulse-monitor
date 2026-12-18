namespace PulseMonitor.Api.Contracts.Requests;

public class CreateMonitorRequest
{
    public required string Name { get; set; }
    public required string Url { get;  set; }
    public int IntervalSeconds { get; set; } = 60;
}