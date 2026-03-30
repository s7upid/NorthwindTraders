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

    public static WebApplicationBuilder AddApplicationServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<ICustomerQueries, CustomerQueries>();
        builder.Services.AddScoped<IProductQueries, ProductQueries>();

        builder.Services.AddHealthChecks()
            .AddCheck("live", () => HealthCheckResult.Healthy(), tags: ["live"])
            .AddDbContextCheck<NorthwindContext>("database", tags: ["ready"]);

        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, token) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();
                }

                HttpContext httpContext = context.HttpContext;
                httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                httpContext.Response.ContentType = "application/problem+json; charset=utf-8";

                ApiProblemBody body = ApiProblems.Create(
                    httpContext,
                    StatusCodes.Status429TooManyRequests,
                    ResultCodes.RateLimited,
                    title: "Too many requests.",
                    detail: "Too many requests. Please try again later.");

                await httpContext.Response.WriteAsJsonAsync(body, cancellationToken: token);
            };

            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            {
                string key = httpContext.Connection.RemoteIpAddress?.ToString()
                    ?? httpContext.Request.Headers.Host.ToString();
                return RateLimitPartition.GetSlidingWindowLimiter(key, _ => new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = 400,
                    Window = TimeSpan.FromMinutes(1),
                    SegmentsPerWindow = 4,
                    AutoReplenishment = true,
                });
            });
        });

        builder.Services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
                ["application/json", "application/problem+json"]);
        });

        return builder;
    }

    public static WebApplicationBuilder AddCorsServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins(
                        "http://localhost:3000",
                        "http://127.0.0.1:3000",
                        "http://localhost:8080",
                        "http://127.0.0.1:8080",
                        "http://localhost",
                        "http://127.0.0.1")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return builder;
    }

    public static WebApplicationBuilder AddWebServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers();
        builder.Services.AddFluentValidationAutoValidation(c => c.DisableDataAnnotationsValidation = true);
        builder.Services.AddValidatorsFromAssemblyContaining<CustomersController>();

        builder.Services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                string? firstDetail = context.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .SelectMany(e => e.Value!.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault();

                Dictionary<string, string[]> errors = context.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .ToDictionary(
                        e => e.Key,
                        e => e.Value!.Errors.Select(err => err.ErrorMessage).ToArray());

                ApiProblemBody body = ApiProblems.Create(
                    context.HttpContext,
                    StatusCodes.Status400BadRequest,
                    ResultCodes.ValidationError,
                    title: "Validation failed.",
                    detail: firstDetail ?? "One or more validation errors occurred.",
                    errors);

                return new BadRequestObjectResult(body);
            };
        });

        builder.Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "Northwind Traders API";
                document.Info.Version = "v1";
                document.Info.Description =
                    "Customer directory, order history, and product catalog. " +
                    "All JSON APIs are under `/api`. " +
                    "Error responses use a single problem JSON shape: title, status, detail, traceId, code, and optional errors (400 validation). " +
                    "Health: `GET /health/live` (liveness), `GET /health/ready` (includes database).";
                return Task.CompletedTask;
            });
        });

        return builder;
    }
}
