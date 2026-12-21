using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Models;
using System.Security.Principal;
using Chess.Data.Repositories;
using Chess.Domain.Responses;
using Chess.Application.Exceptions;

namespace Chess.Application.Services.UserService
{
    public class AccountService
    {
        private PlayerRepository playerRepository = new PlayerRepository();

        public void RegisterPlayer(string nickname, string password)
        {
            if (string.IsNullOrEmpty(nickname) || string.IsNullOrEmpty(password))
                throw new InvalidNickOrPasException("Epmty nickname or password");

            if (playerRepository.CheckPlayerExists(nickname) != null)
                throw new NotUniqueNickException("The nickname already exists");

            if (nickname.Length > 30)
                throw new LongNicknameException("The nickname must not excced 30 characters");

            if (password.Length < 8)
                throw new ShortPasswordException("The password must be at least 8 characters");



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
                TokenService token = new TokenService();

                LoginResponse response = new LoginResponse();
                response.AccessToken = token.GenerateAccessToken(player);
                response.RefreshToken = token.GenerateRefreshToken();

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

            TokenService token = new TokenService();

            LoginResponse response = new LoginResponse();
            response.AccessToken = token.GenerateAccessToken(player);
            response.RefreshToken = token.GenerateRefreshToken();


            tokenRepository.UpdateToken(response.RefreshToken, player.Id);

            return response;
        }
    }
}
