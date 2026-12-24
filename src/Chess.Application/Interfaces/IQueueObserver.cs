using Chess.Application.GameLogic;
using Models;

namespace Chess.Application.Interfaces
{
    public interface IQueueObserver
    {
        void PlayerIsWaiting(Player player);
        void MatchFound(Match match);
    }
}