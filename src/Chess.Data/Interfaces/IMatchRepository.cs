using Chess.Domain.Responses;

namespace Chess.Data.Interfaces
{
    public interface IMatchRepository
    {
        int AddMatch(string type, DateTime startTime, DateTime endTime);
        void AddMatchPlayer(int matchId, int playerId, string result);
        List<MatchHistoryResponse> GetMatchHistory();
        List<LeaderboardResponse> GetLeaderBoard();
    }
}
