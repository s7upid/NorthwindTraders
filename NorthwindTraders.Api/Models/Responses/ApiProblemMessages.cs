namespace NorthwindTraders.Api.Models.Responses;

/// <summary>Client-safe detail strings for problem responses (defense in depth at the HTTP boundary).</summary>
internal static class ApiProblemMessages
{
    public const string ServiceUnavailableDetail = PublicErrorMessages.ServiceUnavailable;

    public const string InternalErrorDetail =
        "An unexpected error occurred while processing your request.";
}
