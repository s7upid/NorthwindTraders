WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddAppTelemetry();
builder.AddDatabaseServices();
builder.Services.AddControllers();

WebApplication app = builder.Build();

app.MapGet(
    "/",
    () => Results.Ok(new
    {
        status = "ok",
        service = "NorthwindTraders.Api",
        note = "Telemetry is on; next commits add the HTTP pipeline and REST endpoints.",
    }));

app.MapGet("/api/db-check", async (NorthwindContext db, CancellationToken cancellationToken) =>
{
    bool canConnect = await db.Database.CanConnectAsync(cancellationToken);
    return Results.Ok(new { canConnect });
});

app.MapControllers();

app.Run();
