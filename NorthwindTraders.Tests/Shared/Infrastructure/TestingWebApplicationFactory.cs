namespace NorthwindTraders.Tests.Shared.Infrastructure;

public sealed class TestingWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder
            .UseEnvironment("Testing")
            .UseSetting("Database:InMemoryName", Guid.NewGuid().ToString("N"));
    }
}
