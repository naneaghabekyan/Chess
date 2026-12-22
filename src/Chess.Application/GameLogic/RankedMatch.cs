using Chess.Data.Repositories;
using Models;

namespace Chess.Application.GameLogic
{

    public class RankedMatch : Match
    {
        public RankedMatch(Player p1, Player p2)
        : base(p1, p2)
        {
        }
        public override void End()
        {
            base.End();
            Winner.Rank += 80;
            PlayerRepository players = new PlayerRepository();
            players.UpdateRank(Winner);
        }

        public override string GetMatchType()
        {
            return "ranked";
        }
    }
}