using Chess.Application.Interfaces;
using Chess.Data.Repositories;
using Chess.Domain.Responses;

namespace Chess.Application.Services.GameService
{
    public class StatisticsService : IStatisticsService
    {

        private MatchRepository History = new MatchRepository();
        public List<MatchHistoryResponse> ShowHistory()
        {
            return History.GetMatchHistory();
        }



        public List<LeaderboardResponse> ShowLeaderBoard()
        {
            return History.GetLeaderBoard();
        }
    }
}
