using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Chess.Data.Repositories;
using Models;

namespace Chess.Application.Services.GameService
{
    public class StatisticsService
    {

        private MatchRepository History = new MatchRepository();
        private PlayerRepository Players = new PlayerRepository();
        public List<MatchHistory> ShowHistory()
        {
            return History.GetMatchHistory();
        }



        public List<Player> ShowLeaderBoard()
        {
            return Players.GetLeaderBoard();
        }
    }
}
