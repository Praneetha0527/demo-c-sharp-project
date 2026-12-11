using Npgsql;
using LibraryHub.Application.Exceptions;
namespace LibraryHub.API.Middleware;
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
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
            if (context.Response.HasStarted)
            {
                throw;
            }
            await HandleExceptionAsync(context, ex);
        }
    }
    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        int statusCode;
        string message;
        switch (exception)
        {
            case AuthenticationException:
                statusCode =
                    StatusCodes.Status401Unauthorized;
                message = exception.Message;
                break;
            case BusinessValidationException:
                statusCode =
                    StatusCodes.Status400BadRequest;
                message = exception.Message;
                break;

            case PostgresException { SqlState: PostgresErrorCodes.UniqueViolation }:
                statusCode = StatusCodes.Status409Conflict;
                message = "A record with the same unique value already exists.";
                break;
            case PostgresException { ConstraintName: "chk_book_issues_due_date" }:
                statusCode = StatusCodes.Status400BadRequest;
                message = "The due date cannot be earlier than the issue date.";
                break;
            case PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation
                or PostgresErrorCodes.CheckViolation or PostgresErrorCodes.NotNullViolation
                or PostgresErrorCodes.StringDataRightTruncation }:
                statusCode = StatusCodes.Status400BadRequest;
                message = "Check required values, field lengths and selected records.";
                break;
            default:
                statusCode =
                    StatusCodes.Status500InternalServerError;
                message =
                    "An unexpected error occurred.";
                _logger.LogError(
                    exception,
                    "Unhandled application exception.");
                break;
        }
        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new
        {
            success = false,
            statusCode,
            message
        });
    }
}