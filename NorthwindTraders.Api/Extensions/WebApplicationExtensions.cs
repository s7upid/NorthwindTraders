namespace NorthwindTraders.Api.Extensions;

public static class WebApplicationExtensions
{
    public static async Task InitializeApplicationAsync(this WebApplication app)
    {
        using CancellationTokenSource linked = CancellationTokenSource.CreateLinkedTokenSource(
            app.Lifetime.ApplicationStopping);

        await DatabaseBootstrap.ApplyIfNeededAsync(app.Configuration, app.Logger, linked.Token);
    }

    public static void ConfigureMiddleware(this WebApplication app)
    {
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                ILoggerFactory loggerFactory = context.RequestServices.GetRequiredService<ILoggerFactory>();
                ILogger log = loggerFactory.CreateLogger("UnhandledException");
                IExceptionHandlerFeature? feature = context.Features.Get<IExceptionHandlerFeature>();
                if (feature?.Error is { } ex)
                {
                    log.LogError(ex, "Unhandled exception for {Method} {Path}",
                        context.Request.Method, context.Request.Path);
                }

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/problem+json; charset=utf-8";

                string detail = app.Environment.IsDevelopment() && feature?.Error is { } devEx
                    ? devEx.Message
                    : "An unexpected error occurred.";

                ApiProblemBody body = ApiProblems.Create(
                    context,
                    StatusCodes.Status500InternalServerError,
                    ResultCodes.InternalError,
                    title: "Server error.",
                    detail: detail);

                await context.Response.WriteAsJsonAsync(body, cancellationToken: context.RequestAborted);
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
