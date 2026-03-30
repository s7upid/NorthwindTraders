namespace NorthwindTraders.Api.Extensions;

public static class ResultHttpExtensions
{
    public static IActionResult ToActionResult<T>(this Result<T> result, ControllerBase controller, ILogger logger)
    {
        if (result.IsSuccess)
        {
            return controller.Ok(result.Value);
        }

        if (result.Code == ResultCodes.NotFound)
        {
            return controller.NotFound();
        }

        if (result.Code == ResultCodes.ServiceUnavailable)
        {
            logger.LogWarning("Service unavailable: {Message}", result.Error);

            return controller.StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new { code = result.Code, message = result.Error });
        }

        logger.LogError("Request failed: {Code} — {Message}", result.Code, result.Error);
        string traceId = Activity.Current?.TraceId.ToString() ?? controller.HttpContext.TraceIdentifier;

        return controller.Problem(
            detail: result.Error,
            statusCode: StatusCodes.Status500InternalServerError,
            title: "An error occurred while processing your request.",
            extensions: new Dictionary<string, object?> { ["traceId"] = traceId });
    }
}
