using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data;
using Models;

namespace Chess
{
    public class StatisticsService
    {

        private MatchReposotory History = new MatchReposotory();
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
