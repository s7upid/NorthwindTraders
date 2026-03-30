namespace NorthwindTraders.Api.Observability;

public static class OpenTelemetryExtensions
{
    public static WebApplicationBuilder AddAppTelemetry(this WebApplicationBuilder builder)
    {
        string serviceName = builder.Configuration["Observability:ServiceName"] ?? "NorthwindTraders.Api";
        string? version = typeof(OpenTelemetryExtensions).Assembly.GetName().Version?.ToString();
        bool consoleTraceExporter = builder.Configuration.GetValue("Observability:EnableConsoleExporter", builder.Environment.IsDevelopment());
        bool consoleMetricsExporter = builder.Configuration.GetValue("Observability:EnableConsoleMetricsExporter", false);

        string? otlpEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT") ?? builder.Configuration["Observability:OtlpEndpoint"];
        bool useOtlp = !string.IsNullOrWhiteSpace(otlpEndpoint);

        void ConfigureOtlp(OtlpExporterOptions o)
        {
            if (!string.IsNullOrWhiteSpace(otlpEndpoint))
            {
                o.Endpoint = new Uri(otlpEndpoint);
            }
        }

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService(serviceName, serviceVersion: version))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation(o =>
                    {
                        o.RecordException = true;
                        o.Filter = ctx => !ctx.Request.Path.StartsWithSegments("/health");
                    })
                    .AddHttpClientInstrumentation(o => o.RecordException = true)
                    .AddEntityFrameworkCoreInstrumentation(o => o.SetDbStatementForText = true)
                    .AddSqlClientInstrumentation(o =>
                    {
                        o.SetDbStatementForText = true;
                        o.RecordException = true;
                    });

                if (useOtlp)
                {
                    tracing.AddOtlpExporter(ConfigureOtlp);
                }

                if (consoleTraceExporter)
                {
                    tracing.AddConsoleExporter();
                }
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation();

                if (useOtlp)
                {
                    metrics.AddOtlpExporter(ConfigureOtlp);
                }

                if (consoleMetricsExporter)
                {
                    metrics.AddConsoleExporter();
                }
            });

        return builder;
    }
}
