using Microsoft.AspNetCore.Diagnostics;
using PCComparator.Application.DTOs.Responses;
using PCComparator.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace PCComparator.API.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);

        var (statusCode, errorCode, message, details) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                "VALIDATION_ERROR",
                "One or more validation errors occurred.",
                validationEx.Errors.SelectMany(kvp =>
                    kvp.Value.Select(msg => new ValidationError(kvp.Key, msg))
                ).ToList()
            ),
            UnauthorizedException unauthorizedEx => (
                HttpStatusCode.Unauthorized,
                "UNAUTHORIZED",
                unauthorizedEx.Message,
                null as List<ValidationError>
            ),
            ForbiddenException forbiddenEx => (
                HttpStatusCode.Forbidden,
                "FORBIDDEN",
                forbiddenEx.Message,
                null as List<ValidationError>
            ),
            NotFoundException notFoundEx => (
                HttpStatusCode.NotFound,
                "NOT_FOUND",
                notFoundEx.Message,
                null as List<ValidationError>
            ),
            ConflictException conflictEx => (
                HttpStatusCode.Conflict,
                "CONFLICT",
                conflictEx.Message,
                null as List<ValidationError>
            ),
            _ => (
                HttpStatusCode.InternalServerError,
                "INTERNAL_ERROR",
                "An internal server error occurred.",
                null as List<ValidationError>
            )
        };

        httpContext.Response.StatusCode = (int)statusCode;
        httpContext.Response.ContentType = "application/json";

        var response = new
        {
            success = false,
            error = new
            {
                code = errorCode,
                message = message,
                details = details
            },
            timestamp = DateTime.UtcNow,
            traceId = httpContext.TraceIdentifier
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await httpContext.Response.WriteAsync(json, cancellationToken);

        return true;
    }
}
