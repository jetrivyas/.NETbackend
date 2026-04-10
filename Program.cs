using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add controller services
builder.Services.AddControllers();

var app = builder.Build();

// Middleware pipeline - order matters:
// 1. Error Handling (outermost - catches all exceptions)
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Authentication (validates token before reaching controllers)
app.UseMiddleware<AuthenticationMiddleware>();

// 3. Logging (innermost - logs after auth passes)
app.UseMiddleware<LoggingMiddleware>();

// Map controller routes
app.MapControllers();

app.Run();
