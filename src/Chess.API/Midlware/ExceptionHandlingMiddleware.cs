using Chess.Application.Exceptions;
using Chess.Domain.Responses;

namespace Chess.API.Midlware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        int statusCode,
        string title,
        string message)
    {
        context.Response.StatusCode = statusCode;

        var response = new GlobalExceptionResponse
        {
            StatusCode = statusCode,
            Title = title,
            ExceptionMessage = message
        };

        await context.Response.WriteAsJsonAsync(response);
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (AppException ex)
        {
            await HandleExceptionAsync(httpContext, ex.StatusCode, ex.Title, ex.Message);
        }
        catch (Exception)
        {
            await HandleExceptionAsync(httpContext, StatusCodes.Status500InternalServerError,
                ExceptionTitles.Unhandled, "Something went wrong. Please try again later.");
        }
    }
}