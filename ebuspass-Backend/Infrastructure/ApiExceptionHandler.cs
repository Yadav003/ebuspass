using System.Net;
using System.Text.Json;
using ebuspass_Backend.Application;
using ebuspass_Backend.Application.Dtos;
using Microsoft.AspNetCore.Diagnostics;

namespace ebuspass_Backend.Infrastructure;

public sealed class ApiExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, response) = exception switch
        {
            Application.ValidationException validationException =>
                (HttpStatusCode.BadRequest,
                 new ApiError("One or more validation errors occurred.", validationException.Errors)),
            ConflictException conflictException =>
                (HttpStatusCode.Conflict,
                 new ApiError(conflictException.Message)),
            EmailDeliveryException emailException =>
                (HttpStatusCode.BadGateway,
                 new ApiError(emailException.Message)),
            _ =>
                (HttpStatusCode.InternalServerError,
                 new ApiError("An unexpected error occurred."))
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled API exception");
        else
            _logger.LogWarning("API request failed with {StatusCode}: {Error}",
                (int)statusCode,
                response.Message);

        httpContext.Response.StatusCode = (int)statusCode;
        httpContext.Response.ContentType = "application/json";
        await JsonSerializer.SerializeAsync(
            httpContext.Response.Body,
            response,
            new JsonSerializerOptions(JsonSerializerDefaults.Web),
            cancellationToken);

        return true;
    }
}
