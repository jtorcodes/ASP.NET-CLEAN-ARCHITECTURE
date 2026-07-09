using Microsoft.AspNetCore.Mvc;
using Server.Application.Common;
using Server.Presentation.Common;

namespace Server.Presentation.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult(this Result result)
    {
        if (result.IsSuccess)
        {
            return new OkResult();
        }

        return MapFailure(result.Error, result.ErrorCode, result.Errors);
    }

    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            return result.Value is null
                ? new OkResult()
                : new OkObjectResult(result.Value);
        }

        return MapFailure(result.Error, result.ErrorCode, result.Errors);
    }

    private static IActionResult MapFailure(string? error, ResultErrorCode? errorCode, IEnumerable<string>? errors)
    {
        var message = error ?? "Request failed.";
        var failureErrors = errors?.ToArray() ?? [message];

        if (errorCode == ResultErrorCode.Validation)
        {
            var validationProblem = ApiProblemFactory.CreateValidationProblemDetails(
                title: "Validation failed",
                detail: message,
                errors: failureErrors);

            return new ObjectResult(validationProblem)
            {
                StatusCode = validationProblem.Status
            };
        }

        var statusCode = errorCode switch
        {
            ResultErrorCode.NotFound => StatusCodes.Status404NotFound,
            ResultErrorCode.Conflict => StatusCodes.Status409Conflict,
            ResultErrorCode.Unauthorized => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status400BadRequest
        };

        var title = errorCode switch
        {
            ResultErrorCode.NotFound => "Resource not found",
            ResultErrorCode.Conflict => "Conflict",
            ResultErrorCode.Unauthorized => "Unauthorized",
            _ => "Bad request"
        };

        var problemDetails = ApiProblemFactory.CreateProblemDetails(
            statusCode: statusCode,
            title: title,
            detail: message,
            errorCode: errorCode,
            errors: failureErrors);

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode
        };
    }
}