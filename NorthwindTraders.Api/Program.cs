WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddDatabaseServices();
builder.Services.AddControllers();

WebApplication app = builder.Build();

app.MapGet(
    "/",
    () => Results.Ok(new
    {
        status = "ok",
        service = "NorthwindTraders.Api",
        note = "EF Core is registered; use /api/db-check to verify the database.",
    }));

app.MapGet("/api/db-check", async (NorthwindContext db, CancellationToken cancellationToken) =>
{
    bool canConnect = await db.Database.CanConnectAsync(cancellationToken);
    return Results.Ok(new { canConnect });
});

app.MapControllers();

app.Run();
