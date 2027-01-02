using System.Reflection;
using Chess.Application.Interfaces;
using Chess.Application.Services.GameService;
using Chess.Application.Services.UserService;
using Chess.Data.Interfaces;
using Chess.Data.Repositories;
using Microsoft.OpenApi.Models;

namespace Chess.API.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                options.IncludeXmlComments(xmlPath);

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {

                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token"
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            { 
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            return services;
        }

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddSingleton<IGameService, GameService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IStatisticsService, StatisticsService>();
            services.AddScoped<ITokenService, TokenService>();

            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddSingleton<IPlayerRepository, PlayerRepository>();
            services.AddScoped<ITokenRepository, TokenRepository>();
            services.AddScoped<IMatchRepository, MatchRepository>();

            return services;
        }
    }
}
