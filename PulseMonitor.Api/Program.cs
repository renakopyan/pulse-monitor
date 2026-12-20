using PulseMonitor.Api.Models;
using PulseMonitor.Api.Services;
using Microsoft.EntityFrameworkCore;
using PulseMonitor.Api.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var connectionString = builder.Configuration
    .GetConnectionString("PulseMonitor")
    ?? throw new InvalidOperationException(
    "Не задана строка подключения PulseMonitor"
);

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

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
builder.Services.AddScoped<IMonitorService, MonitorService>();

var app = builder.Build();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapGet("/dev/monitors", async (
            AppDbContext db,
            CancellationToken ct) =>
        await db.Monitors
            .AsNoTracking()
            .OrderBy(m => m.Id)
            .Where(m => m.IsActive)
            .ToArrayAsync(ct));
}

app.Run();