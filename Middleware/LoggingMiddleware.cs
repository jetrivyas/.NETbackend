namespace UserManagementAPI.Middleware;

// Middleware to log request and response details
public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Log the incoming HTTP method and request path
        _logger.LogInformation("Incoming Request: {Method} {Path}",
            context.Request.Method,
            context.Request.Path);

        // Pass to next middleware
        await _next(context);

        // Log the response status code after the request is processed
        _logger.LogInformation("Response Status: {StatusCode}", context.Response.StatusCode);
    }
}
