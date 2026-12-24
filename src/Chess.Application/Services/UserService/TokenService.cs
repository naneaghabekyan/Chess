using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Chess.Application.Interfaces;
using Chess.Domain.Responses;
using Microsoft.IdentityModel.Tokens;
using Models;

namespace Chess.Application.Services.UserService;

public class TokenService : ITokenService
{
    private const string SecretKey = "naneaghabekyan'sverysecretprotectedkeytogeneratejwt";




    private string GenerateAccessToken(Player account)
    {
        List<Claim> claims = new List<Claim>
        {
            new Claim("nickname", account.Nickname),
            new Claim("id", account.Id.ToString())
        };

        var jwtToken = new JwtSecurityToken(
            expires: DateTime.UtcNow.AddMinutes(2),
            claims: claims,
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey)), SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(jwtToken);
    }

    private string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(randomBytes);
    }

    public LoginResponse GetTokens(Player player)
    {
        LoginResponse response = new LoginResponse();
        response.AccessToken = GenerateAccessToken(player);
        response.RefreshToken = GenerateRefreshToken();

        return response;
    }
}