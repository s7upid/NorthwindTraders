namespace NorthwindTraders.Data.Queries;

internal static class QueryExceptionMapper
{
    public static Result<T> ToFailedResult<T>(
        Exception ex,
        ILogger logger,
        string internalFailureSummary,
        string logMessageTemplate,
        params object?[] logArgs)
    {
        logger.LogError(ex, logMessageTemplate, logArgs);

        if (ex is SqlException)
        {
            return Result<T>.Fail(PublicErrorMessages.ServiceUnavailable, ResultCodes.ServiceUnavailable);
        }

        return Result<T>.Fail(internalFailureSummary, ResultCodes.InternalError);
    }
}
