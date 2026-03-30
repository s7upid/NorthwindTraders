namespace NorthwindTraders.Api.Extensions;

public static class WebApplicationExtensions
{
    public static async Task InitializeApplicationAsync(this WebApplication app)
    {
        await DatabaseBootstrap.ApplyIfNeededAsync(app.Configuration, app.Logger, CancellationToken.None);
    }

    /// <summary>
    /// Opens the EF model and SQL connection pool before the first HTTP request so the initial
    /// heavy query (customer directory with order counts) is less likely to time out.
    /// </summary>
    public static async Task WarmUpDataAccessAsync(this WebApplication app)
    {
        if (app.Environment.IsEnvironment("Testing"))
        {
            return;
        }

        try
        {
            await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<NorthwindContext>();
            _ = await db.Customers.AsNoTracking().OrderBy(c => c.CustomerId).Take(1).CountAsync();
        }
        catch (Exception ex)
        {
            app.Logger.LogWarning(ex, "Database warmup failed; the first API request may be slow or return an error.");
        }
    }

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
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = r => r.Tags.Contains("live") });
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = r => r.Tags.Contains("ready") });

        app.MapControllers();
    }
}
