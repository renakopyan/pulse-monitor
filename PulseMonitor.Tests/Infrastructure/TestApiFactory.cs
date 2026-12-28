using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using PulseMonitor.Api.Controllers;

namespace PulseMonitor.Tests.Infrastructure;

public sealed class TestApiFactory(PostgresFixture fixture)
    : WebApplicationFactory<MonitorsController>
{
    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureHostConfiguration(config =>
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:PulseMonitor"] =
                        fixture.ConnectionString
                }
            )
        );

        return base.CreateHost(builder);
    }
}