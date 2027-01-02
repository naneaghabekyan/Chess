using Chess.Domain.Responses;


namespace Chess.Application.Interfaces
{
    public interface IStatisticsService
    {
        List<MatchHistoryResponse> ShowHistory();
        List<LeaderboardResponse> ShowLeaderBoard();
    }
}