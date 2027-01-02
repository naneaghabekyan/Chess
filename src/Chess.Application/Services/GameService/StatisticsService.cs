using Chess.Application.Interfaces;
using Chess.Data.Interfaces;
using Chess.Domain.Responses;

namespace Chess.Application.Services.GameService
{
    public class StatisticsService : IStatisticsService
    {


        private readonly IMatchRepository _matchRepository;

        public StatisticsService(IMatchRepository matchRepository)
        {
            _matchRepository = matchRepository;
        }
        public List<MatchHistoryResponse> ShowHistory()
        {
            return _matchRepository.GetMatchHistory();
        }



        public List<LeaderboardResponse> ShowLeaderBoard()
        {
            return _matchRepository.GetLeaderBoard();
        }
    }
}
