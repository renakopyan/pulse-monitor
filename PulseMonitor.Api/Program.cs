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
builder.Services.AddScoped<IMonitorService, MonitorService>();

var app = builder.Build();

app.MapControllers();
app.Run();