using Microsoft.AspNetCore.Mvc;
using Server.Application.Common;

namespace Server.Presentation.Common;

public static class ApiProblemFactory
{
    public static ProblemDetails CreateProblemDetails(
        int statusCode,
        string title,
        string detail,
        ResultErrorCode? errorCode = null,
        IEnumerable<string>? errors = null,
        string? traceId = null)
    {
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        };

        problemDetails.Extensions[nameof(traceId)] = traceId;

        if (errorCode is not null)
        {
            problemDetails.Extensions["code"] = errorCode.ToString();
        }

        if (errors is not null)
        {
            problemDetails.Extensions["errors"] = errors.ToArray();
        }

        return problemDetails;
    }

    public static ValidationProblemDetails CreateValidationProblemDetails(
        string title,
        string detail,
        IEnumerable<string> errors,
        string? traceId = null)
    {
        var validationProblemDetails = new ValidationProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = title,
            Detail = detail
        };

        validationProblemDetails.Errors["Request"] = errors.ToArray();
        validationProblemDetails.Extensions[nameof(traceId)] = traceId;
        validationProblemDetails.Extensions["code"] = ResultErrorCode.Validation.ToString();

        return validationProblemDetails;
    }
}