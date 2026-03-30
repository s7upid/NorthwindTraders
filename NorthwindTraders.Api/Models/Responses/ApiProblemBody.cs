using System.Text.Json.Serialization;

namespace NorthwindTraders.Api.Models.Responses;

/// <summary>
/// RFC 7807–aligned problem envelope used for all non-success API responses (validation, not found, rate limits, and server errors).
/// </summary>
public sealed class ApiProblemBody
{
    public required string Title { get; init; }

    public required int Status { get; init; }

    public required string Detail { get; init; }

    public required string TraceId { get; init; }

    public required string Code { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string[]>? Errors { get; init; }
}

public static class ApiProblems
{
    public static ApiProblemBody Create(
        HttpContext httpContext,
        int statusCode,
        string code,
        string title,
        string detail,
        IReadOnlyDictionary<string, string[]>? errors = null)
    {
        string traceId = Activity.Current?.TraceId.ToString() ?? httpContext.TraceIdentifier;

        return new ApiProblemBody
        {
            Title = title,
            Status = statusCode,
            Detail = detail,
            TraceId = traceId,
            Code = code,
            Errors = errors,
        };
    }
}
