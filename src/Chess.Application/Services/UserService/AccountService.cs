using Microsoft.AspNetCore.Identity;
using Models;
using Chess.Data.Repositories;
using Chess.Domain.Responses;
using Chess.Application.Exceptions;
using Chess.Application.Interfaces;

namespace Chess.Application.Services.UserService
{
    public class AccountService : IAccountService
    {
        private PlayerRepository playerRepository = new PlayerRepository();
        private readonly ITokenService _tokenService;

        public AccountService(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        public void RegisterPlayer(string nickname, string password)
        {
            if (string.IsNullOrEmpty(nickname) || string.IsNullOrEmpty(password))
                throw new InvalidNickOrPasException("Epmty nickname or password");

            if (nickname.Length > 30)
                throw new LongNicknameException("The nickname must not excced 30 characters");

            if (password.Length < 8)
                throw new ShortPasswordException("The password must be at least 8 characters");

            if (playerRepository.CheckPlayerExists(nickname) != null)
                throw new NotUniqueNickException("The nickname already exists");


            Player player = new Player(nickname);

            var pas = new PasswordHasher<Player>().HashPassword(player, password);
            player.PasswordHash = pas;


            playerRepository.AddPlayer(player);


        }


        public LoginResponse Login(string nickname, string password)
        {
            Player player = playerRepository.CheckPlayerExists(nickname);

            if (player == null)
                throw new PlayerNotFoundException("Incorrect login");

            var result = new PasswordHasher<Player>().VerifyHashedPassword(player, player.PasswordHash, password);
            if (result == PasswordVerificationResult.Success)
            {
                var response = _tokenService.GetTokens(player);

                TokenRepository tokenRepository = new TokenRepository();
                tokenRepository.AddRefreshToken(response.RefreshToken, player.Id);

                return response;
            }
            else
            {
                throw new IncorrectPasswordException("Incorrect password");
            }

        }


        public LoginResponse GetToken(string refreshToken)
        {
            TokenRepository tokenRepository = new TokenRepository();

            Player player = tokenRepository.CheckRefreshToken(refreshToken);

            if (player == null)
                throw new InValidRefreshTokenException("Your refresh token wasn not found.");

            var response = _tokenService.GetTokens(player);


            tokenRepository.UpdateToken(response.RefreshToken, refreshToken);

            return response;
        }
    }
}
