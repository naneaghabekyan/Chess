using Chess.Domain.Responses;
using Models;

namespace Chess.Application.Interfaces
{
    public interface ITokenService
    {
        LoginResponse GetTokens(Player player);
    }
}