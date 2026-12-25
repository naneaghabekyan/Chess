using Chess.API.Extensions;
using Chess.API.Midlware;
using Chess.Application.Services.GameService;
using Chess.Application.Services.UserService;
using Chess.Application.Interfaces;
using Chess.Data.Interfaces;
using Chess.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IGameService, GameService>();
builder.Services.AddSingleton<IPlayerRepository, PlayerRepository>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();
builder.Services.AddScoped<IMatchRepository, MatchRepository>();


builder.Services.AddSwagger();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddAuth();
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

await app.RunAsync();
