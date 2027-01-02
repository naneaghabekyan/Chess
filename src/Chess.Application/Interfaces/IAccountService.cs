using Chess.Domain.Responses;
using Chess.Domain.Requests;

namespace Chess.Application.Interfaces
{
    public interface IAccountService
    {
        void RegisterPlayer(RegisterRequest request);
        LoginResponse Login(LoginRequest request);

        LoginResponse GetToken(string refreshToken);
    }
}