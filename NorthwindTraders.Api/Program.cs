WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

WebApplication app = builder.Build();

app.MapGet(
    "/",
    () => Results.Ok(new { status = "ok", service = "NorthwindTraders.Api", note = "Northwind data and telemetry are wired in the following commits." }));

app.MapControllers();

app.Run();
