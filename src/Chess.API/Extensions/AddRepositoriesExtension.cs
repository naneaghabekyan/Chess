using Chess.Data.Interfaces;
using Chess.Data.Repositories;

namespace Chess.API.Extensions
{
    public static class AddRepositoriesExtension
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddSingleton<IPlayerRepository, PlayerRepository>();
            services.AddScoped<ITokenRepository, TokenRepository>();
            services.AddScoped<IMatchRepository, MatchRepository>();

            return services;
        }
    }
}
