using Chess.API.Midlware;

namespace Chess.API.Extensions
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder services)
            => services.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}