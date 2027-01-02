using Models;

namespace Chess.Data.Interfaces
{
    public interface ITokenRepository
    {
        void AddRefreshToken(string value, int playerID);
        void UpdateToken(string newvalue, string oldvalue);
        Player CheckRefreshToken(string value);
    }
}
