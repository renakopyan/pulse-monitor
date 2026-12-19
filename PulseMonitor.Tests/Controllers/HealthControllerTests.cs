using Microsoft.AspNetCore.Mvc.Testing;
using PulseMonitor.Api.Controllers;

namespace PulseMonitor.Tests.Controllers;

public class HealthControllerTests
{
    [Fact]
    public async Task GetHealth_ReturnsHealthy()
    {
        using var app = new WebApplicationFactory<HealthController>();
        using var client = app.CreateClient();
        
        var response = await client.GetAsync("/health");
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal("Healthy", content);
    }
}