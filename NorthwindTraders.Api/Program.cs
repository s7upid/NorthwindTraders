WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddAppTelemetry();
builder.AddDatabaseServices();
builder.AddApplicationServices();
builder.AddCorsServices();
builder.AddWebServices();

WebApplication app = builder.Build();

await app.InitializeApplicationAsync();

app.ConfigureMiddleware();
app.ConfigureEndpoints();

app.Run();
