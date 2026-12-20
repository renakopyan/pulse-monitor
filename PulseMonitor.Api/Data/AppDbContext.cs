using Microsoft.EntityFrameworkCore;
using PulseMonitor.Api.Models;

namespace PulseMonitor.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<WebsiteMonitor> Monitors => Set<WebsiteMonitor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var monitor = modelBuilder.Entity<WebsiteMonitor>();
        
        monitor.ToTable("monitors", "public");
        
        monitor.Property(m => m.Id).HasColumnName("id");
        monitor.Property(m => m.Name).HasColumnName("name");
        monitor.Property(m => m.Url).HasColumnName("url");
        monitor.Property(m => m.IntervalSeconds).HasColumnName("interval_seconds");
        monitor.Property(m => m.IsActive).HasColumnName("is_active");
        monitor.Property(m => m.CreatedAt).HasColumnName("created_at");
    }
}