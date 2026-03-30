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
            ApiProblemBody body = ApiProblems.Create(
                controller.HttpContext,
                StatusCodes.Status404NotFound,
                ResultCodes.NotFound,
                title: "Not found.",
                detail: result.Error ?? "The requested resource was not found.");

            return controller.NotFound(body);
        }

        if (result.Code == ResultCodes.ServiceUnavailable)
        {
            logger.LogWarning("Service unavailable (internal detail logged): {Message}", result.Error);

            ApiProblemBody body = ApiProblems.Create(
                controller.HttpContext,
                StatusCodes.Status503ServiceUnavailable,
                ResultCodes.ServiceUnavailable,
                title: "Service unavailable.",
                detail: ApiProblemMessages.ServiceUnavailableDetail);

            return controller.StatusCode(StatusCodes.Status503ServiceUnavailable, body);
        }

        logger.LogError("Request failed: {Code} — {Message}", result.Code, result.Error);
        string code = result.Code ?? ResultCodes.InternalError;
        ApiProblemBody problem = ApiProblems.Create(
            controller.HttpContext,
            StatusCodes.Status500InternalServerError,
            code,
            title: "An error occurred while processing your request.",
            detail: ApiProblemMessages.InternalErrorDetail);

        return controller.StatusCode(StatusCodes.Status500InternalServerError, problem);
    }
}
