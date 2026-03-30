namespace NorthwindTraders.Api.Extensions;

public static class WebApplicationExtensions
{
    public static void ConfigureMiddleware(this WebApplication app)
    {
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                var loggerFactory = context.RequestServices.GetRequiredService<ILoggerFactory>();
                var log = loggerFactory.CreateLogger("UnhandledException");
                var feature = context.Features.Get<IExceptionHandlerFeature>();
                if (feature?.Error is { } ex)
                {
                    log.LogError(ex, "Unhandled exception for {Method} {Path}",
                        context.Request.Method, context.Request.Path);
                }

                string traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new
                {
                    title = "Server error",
                    status = 500,
                    traceId,
                    detail = app.Environment.IsDevelopment() && feature?.Error is { } devEx
                        ? devEx.Message
                        : "An unexpected error occurred.",
                });
            });
        });

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "Northwind Traders API v1");
                options.RoutePrefix = "swagger";
            });
        }
        else if (!app.Environment.IsEnvironment("Testing"))
        {
            app.UseHsts();
        }

        app.UseResponseCompression();
        app.UseCors();
        app.UseRateLimiter();
    }

    public static void ConfigureEndpoints(this WebApplication app)
    {
        app.MapGet(
            "/",
            () => Results.Ok(new
            {
                status = "ok",
                service = "NorthwindTraders.Api",
                note = "REST endpoints and request validation are added in the next commits.",
            }));

        app.MapGet("/api/db-check", async (NorthwindContext db, CancellationToken cancellationToken) =>
        {
            bool canConnect = await db.Database.CanConnectAsync(cancellationToken);
            return Results.Ok(new { canConnect });
        });

        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = r => r.Tags.Contains("live") });
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = r => r.Tags.Contains("ready") });

        app.MapControllers();
    }
}
