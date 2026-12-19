using PulseMonitor.Api.Models;
using PulseMonitor.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var monitors = new List<WebsiteMonitor>();

var google = new WebsiteMonitor
{
    Id = 1,
    Name = "Google",
    Url = "https://google.com"
};

var github = new WebsiteMonitor
{
    Id = 2,
    Name = "GitHub",
    Url = "https://github.com"
};

var ati = new WebsiteMonitor
{
    Id = 3,
    Name = "Ati",
    Url = "https://ati.su"
};

monitors.Add(google);
monitors.Add(github);
monitors.Add(ati);

builder.Services.AddSingleton(monitors);
builder.Services.AddSingleton<IMonitorService, MonitorService>();

var app = builder.Build();

app.MapControllers();
app.Run();