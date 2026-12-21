using Models;

namespace Chess
{
    public interface IQueueObserver
    {
        void PlayerIsWaiting(Player player);
        void MatchFound(Match match);
    }
}