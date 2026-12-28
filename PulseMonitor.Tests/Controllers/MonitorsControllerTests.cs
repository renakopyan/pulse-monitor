using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using PulseMonitor.Api.Contracts.Requests;
using PulseMonitor.Api.Controllers;
using PulseMonitor.Api.Models;
using Microsoft.EntityFrameworkCore;
using PulseMonitor.Tests.Infrastructure;

namespace PulseMonitor.Tests.Controllers;

public class MonitorsControllerTests(PostgresFixture fixture)
    : IClassFixture<PostgresFixture>, IAsyncLifetime
{
    public async Task InitializeAsync()
    {
        await using var db = fixture.CreateDbContext();

        await db.Monitors.ExecuteDeleteAsync();
    }
    
    private async Task<WebsiteMonitor> SeedMonitorAsync(string name)
    {
        await using var db = fixture.CreateDbContext();

        var monitor = new WebsiteMonitor
        {
            Name = name,
            Url = $"https://example.com/{name}"
        };

        db.Monitors.Add(monitor);
        await db.SaveChangesAsync();

        return monitor;
    }

    public Task DisposeAsync() => Task.CompletedTask;
    
    [Fact]
    public async Task Create_FtpUrl_ReturnsBadRequest()
    {
        // Arrange
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();

        var request = new
        {
            Name = "Google",
            Url = "ftp://google.com",
            IntervalSeconds = 60
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/monitors", request
        );

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsMonitor()
    {
        // Arrange
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();

        var existing = await SeedMonitorAsync("Google");

        // Act
        var response = await client.GetAsync(
            $"/monitors/{existing.Id}"
        );

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var monitor = await response.Content
            .ReadFromJsonAsync<WebsiteMonitor>();

        Assert.NotNull(monitor);
        Assert.Equal(existing.Id, monitor.Id);
        Assert.Equal(existing.Name, monitor.Name);
    }
    
    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedMonitor()
    {
        // Arrange
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();

        var request = new CreateMonitorRequest
        {
            Name = "Yandex",
            Url = "https://yandex.ru",
            IntervalSeconds = 120
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/monitors", request
        );

        var monitor = await response.Content
            .ReadFromJsonAsync<WebsiteMonitor>();

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(monitor);
        Assert.Equal(request.Name, monitor.Name);
        Assert.Equal(request.Url, monitor.Url);
        Assert.Equal(request.IntervalSeconds, monitor.IntervalSeconds);
        Assert.True(monitor.IsActive);
        Assert.NotNull(response.Headers.Location);
    }
    
    [Theory]
    [InlineData(9, HttpStatusCode.BadRequest)]
    [InlineData(10, HttpStatusCode.Created)]
    [InlineData(3600, HttpStatusCode.Created)]
    [InlineData(3601, HttpStatusCode.BadRequest)]
    public async Task Create_IntervalSeconds_ReturnsExpectedStatus(
        int intervalSeconds,
        HttpStatusCode expectedStatus)
    {
        // Arrange
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();

        var request = new
        {
            Name = "Google",
            Url = "https://google.com",
            IntervalSeconds = intervalSeconds
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/monitors", request
        );

        // Assert
        Assert.Equal(expectedStatus, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsThreeMonitors()
    {
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();
        
        await SeedMonitorAsync("Google");
        await SeedMonitorAsync("Yandex");
        await SeedMonitorAsync("Bing");
        
        var response = await client.GetAsync("/monitors");
        var monitors = await response.Content
            .ReadFromJsonAsync<List<WebsiteMonitor>>();

        Assert.NotNull(monitors);
        Assert.Equal(3, monitors.Count);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();
        
        var response = await client.GetAsync("/monitors/42");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_EmptyName_ReturnsBadRequest()
    {
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();

        var request = new
        {
            Name = "",
            Url = "https://google.com",
            IntervalSeconds = 60,
        };
        
        var response = await client.PostAsJsonAsync("/monitors",  request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("fpt://google.com", HttpStatusCode.BadRequest)]
    [InlineData("  ", HttpStatusCode.BadRequest)]
    public async Task Create_InvalidUrl_ReturnsBadRequest(string url, HttpStatusCode expectedStatus)
    {
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();

        var request = new
        {
            Name = "Catalogs",
            Url = url,
            IntervalSeconds = 60,
        };
        
        var response = await client.PostAsJsonAsync("/monitors", request);
        Assert.Equal(expectedStatus, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutInterval_UsesDefaultValue()
    {
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();

        var request = new
        {
            Name = "Google",
            Url = "https://google.com",
        };
        
        var response = await client.PostAsJsonAsync("/monitors", request);
        
        var monitor = await response.Content
            .ReadFromJsonAsync<WebsiteMonitor>();
        
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(monitor);
        Assert.Equal(60, monitor.IntervalSeconds);
    }

    [Fact]
    public async Task Update_ValidRequest_UpdatesMonitor()
    {
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();
        
        var existing = await SeedMonitorAsync("Google");

        WebsiteMonitor request = new WebsiteMonitor
        {
            Name = "Yandex",
            Url = "https://yandex.ru",
            IntervalSeconds = 120,
            IsActive = true,
        };

        var response = await client.PutAsJsonAsync(
            $"/monitors/{existing.Id}", request
        );
        
        var monitor = await response.Content
            .ReadFromJsonAsync<WebsiteMonitor>();
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(monitor);
        Assert.Equal(existing.Id, monitor.Id);
        Assert.Equal("Yandex", monitor.Name);
        Assert.Equal(existing.IntervalSeconds, monitor.IntervalSeconds);
        Assert.True(monitor.IsActive);
    }

    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();

        var request = new UpdateMonitorRequest
        {
            Name = "Google",
            Url = "https://google.com",
            IntervalSeconds = 60,
            IsActive = true,
        };
        
        var response = await client.PutAsJsonAsync("/monitors/42", request);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotNull(response);
    }

    [Fact]
    public async Task Delete_ExistingId_ReturnsNoContent()
    {
        using var factory = new TestApiFactory(fixture);
        using var client = factory.CreateClient();
        
        var existing = await SeedMonitorAsync("Google");
        
        var response = await client.DeleteAsync($"/monitors/{existing.Id}");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(response);
        Assert.True(response.IsSuccessStatusCode);
    }
}