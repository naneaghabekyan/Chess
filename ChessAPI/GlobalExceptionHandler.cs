using Microsoft.AspNetCore.Diagnostics;
using Models;

namespace ChessAPI;


    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var response = new GlobalExceptionResponse
            {
                StatusCode = StatusCodes.Status500InternalServerError,
                Title = "Unhandled exception occured",
                ExceptionMessage = exception.Message
            };
            
           httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
           await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
        }
    }

