namespace NorthwindTraders.Data.Results;

/// <summary>
/// Safe, stable strings suitable for external API problem details (no stack, host, or provider hints).
/// </summary>
public static class PublicErrorMessages
{
    public const string ServiceUnavailable =
        "The service is temporarily unavailable. Please try again later.";
}
