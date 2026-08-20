namespace Redarbor.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (EmployeeNotFoundException exception)
        {
            await WriteProblemDetailsAsync(
                context,
                HttpStatusCode.NotFound,
                "Employee not found",
                exception.Message);
        }
        catch (Exception)
        {
            await WriteProblemDetailsAsync(
                context,
                HttpStatusCode.InternalServerError,
                "Server error",
                "An unexpected error occurred.");
        }
    }

    private static Task WriteProblemDetailsAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string title,
        string detail)
    {
        context.Response.StatusCode = (int)statusCode;
        return context.Response.WriteAsJsonAsync(new
        {
            Title = title,
            Status = (int)statusCode,
            Detail = detail
        });
    }
}
