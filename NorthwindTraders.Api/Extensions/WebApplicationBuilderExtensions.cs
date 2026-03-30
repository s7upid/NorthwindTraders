namespace NorthwindTraders.Api.Extensions;

public static class WebApplicationBuilderExtensions
{
    public static WebApplicationBuilder AddDatabaseServices(this WebApplicationBuilder builder)
    {
        string? northwindConnection = builder.Configuration.GetConnectionString("Northwind");
        string databaseProvider = builder.Configuration["Database:Provider"] ?? "SqlServer";
        string inMemoryName = builder.Configuration["Database:InMemoryName"] ?? "TestDb";

        builder.Services.AddDbContext<NorthwindContext>(options =>
        {
            if (string.Equals(databaseProvider, "InMemory", StringComparison.OrdinalIgnoreCase))
            {
                options.UseInMemoryDatabase(inMemoryName);
            }
            else if (!string.IsNullOrWhiteSpace(northwindConnection))
            {
                options.UseSqlServer(northwindConnection, sql => sql.CommandTimeout(120));
            }
            else
            {
                throw new InvalidOperationException(
                    "ConnectionStrings:Northwind is required when Database:Provider is SqlServer (or unset). " +
                    "For integration tests, set Database:Provider to InMemory in appsettings.Testing.json.");
            }
        });

        return builder;
    }
}
