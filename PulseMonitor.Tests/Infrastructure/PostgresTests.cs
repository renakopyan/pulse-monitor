using Microsoft.EntityFrameworkCore;

namespace PulseMonitor.Tests.Infrastructure;

public class PostgresTests(PostgresFixture fixture)
    : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task FreshDatabase_HasEmptyMonitorsTable()
    {
        await using var db = fixture.CreateDbContext();

        var monitors = await db.Monitors.ToListAsync();

        Assert.Empty(monitors);
    }
}