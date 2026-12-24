using Chess.Domain.Responses;

namespace Chess.Application.Interfaces
{
    public interface IAccountService
    {
        void RegisterPlayer(string nickname, string password);
        LoginResponse Login(string nickname, string password);

        LoginResponse GetToken(string refreshToken);
    }
}