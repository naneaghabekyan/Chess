using Chess.Application.Interfaces;
using Chess.Application.Services.GameService;
using Chess.Application.Services.UserService;

namespace Chess.API.Extensions
{
    public static class AddServicesExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services) 
        {
            services.AddSingleton<IGameService, GameService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IStatisticsService, StatisticsService>();
            services.AddScoped<ITokenService, TokenService>();

            return services;
        }
    }
}
