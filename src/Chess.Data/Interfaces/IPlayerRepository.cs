using Models;

namespace Chess.Data.Interfaces
{
    public interface IPlayerRepository
    {
        void AddPlayer(Player player);
        Player CheckPlayerExists(string nickname);
        void UpdateRank(Player player);
        Player GetPlayerById(int id);
    }
}
