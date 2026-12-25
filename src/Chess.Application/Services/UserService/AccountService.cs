using Microsoft.AspNetCore.Identity;
using Models;
using Chess.Domain.Responses;
using Chess.Application.Exceptions;
using Chess.Application.Interfaces;
using Chess.Data.Interfaces;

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

        public void RegisterPlayer(string nickname, string password)
        {
            if (string.IsNullOrEmpty(nickname) || string.IsNullOrEmpty(password))
                throw new InvalidNickOrPasException("Epmty nickname or password");

            if (nickname.Length > 30)
                throw new LongNicknameException("The nickname must not excced 30 characters");

            if (password.Length < 8)
                throw new ShortPasswordException("The password must be at least 8 characters");

            if (_playerRepository.CheckPlayerExists(nickname) != null)
                throw new NotUniqueNickException("The nickname already exists");


            Player player = new Player(nickname);

            var pas = new PasswordHasher<Player>().HashPassword(player, password);
            player.PasswordHash = pas;


            _playerRepository.AddPlayer(player);


        }


        public LoginResponse Login(string nickname, string password)
        {
            Player player = _playerRepository.CheckPlayerExists(nickname);

            if (player == null)
                throw new PlayerNotFoundException("Incorrect login");

            var result = new PasswordHasher<Player>().VerifyHashedPassword(player, player.PasswordHash, password);
            if (result == PasswordVerificationResult.Success)
            {
                var response = _tokenService.GetTokens(player);

                _tokenRepository.AddRefreshToken(response.RefreshToken, player.Id);

                return response;
            }
            else
            {
                throw new IncorrectPasswordException("Incorrect password");
            }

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
