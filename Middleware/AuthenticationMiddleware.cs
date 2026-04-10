namespace UserManagementAPI.Middleware;

// Middleware to validate a simple hardcoded token from the Authorization header
public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private const string ValidToken = "mysecrettoken";

    public AuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Check if Authorization header is present
        if (!context.Request.Headers.TryGetValue("Authorization", out var token))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized: Missing token.");
            return;
        }

        // Validate the token value against the hardcoded secret
        if (token != ValidToken)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized: Invalid token.");
            return;
        }

        // Token is valid, continue to next middleware
        await _next(context);
    }
}
