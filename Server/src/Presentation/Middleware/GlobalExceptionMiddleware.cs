using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Server.Presentation.Common;

namespace Server.Presentation.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Uncaught exception");

            var problemDetails = MapException(exception, context.TraceIdentifier);

            context.Response.Clear();
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails));
        }
    }

    private ProblemDetails MapException(Exception exception, string traceId)
    {
        var includeDetails = _environment.IsDevelopment();

        return exception switch
        {
            ValidationException validationException =>
                ApiProblemFactory.CreateValidationProblemDetails(
                    title: "Validation failed",
                    detail: includeDetails ? validationException.Message : "One or more validation errors occurred.",
                    errors: validationException.Errors.Select(error => error.ErrorMessage),
                    traceId: traceId),
            UnauthorizedAccessException =>
                ApiProblemFactory.CreateProblemDetails(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Unauthorized",
                    detail: includeDetails ? exception.Message : "You are not authorized to perform this action.",
                    errorCode: null,
                    errors: null,
                    traceId: traceId),
            KeyNotFoundException =>
                ApiProblemFactory.CreateProblemDetails(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Resource not found",
                    detail: includeDetails ? exception.Message : "The requested resource was not found.",
                    errorCode: null,
                    errors: null,
                    traceId: traceId),
            ArgumentException =>
                ApiProblemFactory.CreateProblemDetails(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Bad request",
                    detail: includeDetails ? exception.Message : "The request is invalid.",
                    errorCode: null,
                    errors: null,
                    traceId: traceId),
            InvalidOperationException =>
                ApiProblemFactory.CreateProblemDetails(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Conflict",
                    detail: includeDetails ? exception.Message : "The request could not be completed due to a conflict.",
                    errorCode: null,
                    errors: null,
                    traceId: traceId),
            _ =>
                ApiProblemFactory.CreateProblemDetails(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Internal server error",
                    detail: includeDetails ? exception.Message : "An unexpected error occurred.",
                    errorCode: null,
                    errors: null,
                    traceId: traceId)
        };
    }
}