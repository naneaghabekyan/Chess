using Models;

namespace Chess.Application.GameLogic
{
    public class CasualMatch : Match
    {
        public CasualMatch(Player p1, Player p2)
        : base(p1, p2)
        {
        }


        public override string GetMatchType()
        {
            return "casual";
        }
    }
}