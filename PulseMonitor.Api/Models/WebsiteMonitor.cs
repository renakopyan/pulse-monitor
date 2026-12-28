namespace PulseMonitor.Api.Models;

public class WebsiteMonitor
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Url { get; set; }
    public int IntervalSeconds { get; set; } = 60;
    public int TimeoutSeconds { get; set; } = 10;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    
    // Количество повторных попыток проверки сайта.
    public int RetryCount { get; set; } = 3;
}