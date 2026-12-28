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
        
        monitor.ToTable("monitors", "public", t =>
        {
            t.HasCheckConstraint(
                "monitors_name_check", "btrim(name) <> ''");

            t.HasCheckConstraint(
                "monitors_url_check", "btrim(url) <> ''");

            t.HasCheckConstraint(
                "monitors_interval_seconds_check",
                "interval_seconds BETWEEN 10 AND 3600");
        });

        monitor.HasKey(m => m.Id)
            .HasName("monitors_pkey");

        monitor.Property(m => m.Id)
            .UseIdentityAlwaysColumn();

        monitor.Property(m => m.IntervalSeconds)
            .HasDefaultValue(60);

        monitor.Property(m => m.IsActive)
            .HasDefaultValue(true);

        monitor.Property(m => m.CreatedAt)
            .HasDefaultValueSql("now()");
        
        monitor.Property(m => m.TimeoutSeconds)
            .HasColumnName("timeout_seconds")
            .HasDefaultValue(10);

        monitor.Property(m => m.RetryCount)
            .HasColumnName("retry_count")
            .HasDefaultValue(3);
        
        monitor.Property(m => m.Id).HasColumnName("id");
        monitor.Property(m => m.Name).HasColumnName("name");
        monitor.Property(m => m.Url).HasColumnName("url");
        monitor.Property(m => m.IntervalSeconds).HasColumnName("interval_seconds");
        monitor.Property(m => m.IsActive).HasColumnName("is_active");
        monitor.Property(m => m.CreatedAt).HasColumnName("created_at");
    }
}