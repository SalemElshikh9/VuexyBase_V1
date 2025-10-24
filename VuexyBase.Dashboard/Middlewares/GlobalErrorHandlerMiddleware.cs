using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

public class GlobalErrorHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalErrorHandlerMiddleware> _logger;

    public GlobalErrorHandlerMiddleware(RequestDelegate next, ILogger<GlobalErrorHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }

        // Handle specific status codes only if response hasn't started
        if (context.Response.StatusCode >= 400 && !context.Response.HasStarted)
        {
            await HandleStatusCodeAsync(context);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // Check if response has already started
        if (context.Response.HasStarted)
        {
            _logger.LogError(exception, "Response has already started, cannot handle exception");
            return;
        }

        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        var errorId = Guid.NewGuid().ToString();
        _logger.LogError(exception, "Error ID: {ErrorId}", errorId);

        if (context.Request.Path.StartsWithSegments("/api"))
        {
            // API error response
            var response = new
            {
                error = "An internal server error occurred",
                errorId = errorId,
                timestamp = DateTime.UtcNow
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
        else
        {
            // Web page error response
            context.Response.Redirect($"/Home/Error?statusCode=500&errorId={errorId}");
        }
    }

    private async Task HandleStatusCodeAsync(HttpContext context)
    {
        // Double check that response hasn't started
        if (context.Response.HasStarted)
        {
            return;
        }

        var statusCode = context.Response.StatusCode;
        var path = context.Request.Path;

        _logger.LogWarning("Status code {StatusCode} for path {Path}", statusCode, path);

        if (context.Request.Path.StartsWithSegments("/api"))
        {
            // Don't redirect API requests
            return;
        }

        // Generate unique error ID
        var errorId = Guid.NewGuid().ToString();

        string redirectPath = $"/Home/Error?statusCode={statusCode}&errorId={errorId}";

        context.Response.Redirect(redirectPath);
    }
}
