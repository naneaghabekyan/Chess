using Microsoft.AspNetCore.Identity;
using Models;
using Chess.Domain.Responses;
using Chess.Application.Exceptions;
using Chess.Application.Interfaces;
using Chess.Data.Interfaces;
using Chess.Domain.Requests;

namespace Chess.Application.Services.UserService
{
    public class AccountService : IAccountService
    {
        
        private readonly ITokenService _tokenService;
        private readonly ITokenRepository _tokenRepository;
        private readonly IPlayerRepository _playerRepository;
        

        public AccountService(ITokenService tokenService, ITokenRepository tokenRepository, IPlayerRepository playerRepository)
        {
            _tokenService = tokenService;
            _tokenRepository = tokenRepository;
            _playerRepository = playerRepository;
        }

        public void RegisterPlayer(RegisterRequest request)
        {
            if (_playerRepository.CheckPlayerExists(request.Nickname) != null)
                throw new NotUniqueNickException("The nickname already exists");


            Player player = new Player(request.Nickname);

            var pas = new PasswordHasher<Player>().HashPassword(player, request.Password);
            player.PasswordHash = pas;


            _playerRepository.AddPlayer(player);


        }


        public LoginResponse Login(LoginRequest request)
        {
            Player player = _playerRepository.CheckPlayerExists(request.Nickname);

            if (player == null)
                throw new PlayerNotFoundException("Incorrect login");

            var result = new PasswordHasher<Player>().VerifyHashedPassword(player, player.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
                throw new IncorrectPasswordException("Incorrect password");

            var response = _tokenService.GetTokens(player);
            _tokenRepository.AddRefreshToken(response.RefreshToken, player.Id);

            return response;

        }


        public LoginResponse GetToken(string refreshToken)
        {

            Player player = _tokenRepository.CheckRefreshToken(refreshToken);

            if (player == null)
                throw new InValidRefreshTokenException("Your refresh token wasn not found.");

            var response = _tokenService.GetTokens(player);


            _tokenRepository.UpdateToken(response.RefreshToken, refreshToken);

            return response;
        }
    }
}
