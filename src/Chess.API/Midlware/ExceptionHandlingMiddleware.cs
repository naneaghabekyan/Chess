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
        catch (PlayerNotFoundException ex)
        {
            await HandleExceptionAsync(httpContext, StatusCodes.Status404NotFound, "Player not found", ex.Message);
        }
        catch (IncorrectPasswordException ex)
        {
            await HandleExceptionAsync(httpContext, StatusCodes.Status401Unauthorized, "Incorrect password", ex.Message);
        }
        catch (InValidRefreshTokenException ex)
        {
            await HandleExceptionAsync(httpContext, StatusCodes.Status401Unauthorized, "Invalid refresh token", ex.Message);
        }
        catch (NotUniqueNickException ex)
        {
            await HandleExceptionAsync(httpContext, StatusCodes.Status409Conflict, "Nickname already exists", ex.Message);
        }
        catch (IncorrectMatchTypeException ex)
        {
            await HandleExceptionAsync(httpContext, StatusCodes.Status400BadRequest, "Incorrect match type", ex.Message);
        }
        catch (IncorrectMatchIdException ex)
        {
            await HandleExceptionAsync(httpContext, StatusCodes.Status400BadRequest, "Incorrect match id", ex.Message);
        }
        catch (InvalidMoveException ex)
        {
            await HandleExceptionAsync(httpContext, StatusCodes.Status400BadRequest, "Invalid move", ex.Message);
        }
        catch (Exception)
        {
            await HandleExceptionAsync(httpContext, StatusCodes.Status500InternalServerError,
                "Unhandled exception occured", "Something went wrong. Please try again later.");
        }
    }
}