using Models;

namespace Chess
{
    public static class MatchFactory
    {
        public static Match CreateMatch(string matchType, Player p1, Player p2)
        {
            if (matchType.ToLower() == "ranked")
                return new RankedMatch(p1, p2);
            else
                return new CasualMatch(p1, p2);
        }


    }
}