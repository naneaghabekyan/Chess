using Chess.Domain.Responses;


namespace Chess.Application.Interfaces
{
    public interface IGameService
    {
        MatchResponse JoinMatch(int playerId, string matchType);
        MatchResponse StartMatch(int id);
        void MakeMove(int id, string pos);
        bool GameIsOver(int id);
        List<string> GetMessages(int playerId);
    }
}