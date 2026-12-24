using Chess.Data.Repositories;
using Models;
using Chess.Domain.Responses;

namespace Chess.Application.Services.GameService
{
    public class StatisticsService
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
