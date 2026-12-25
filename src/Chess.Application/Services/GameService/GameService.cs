using Chess.Application.GameLogic;
using Chess.Application.Interfaces;
using Chess.Data.Interfaces;
using Models;
using Chess.Application.Exceptions;
using Chess.Domain.Responses;

namespace Chess.Application.Services.GameService
{
    public class GameService : IGameService
    {

        private Queue<Player> RankedQueue = new Queue<Player>();
        private Queue<Player> CasualQueue = new Queue<Player>();
        private Dictionary<int, Match> ActiveMatches = new Dictionary<int, Match>();
        private PlayerNotifier Notifier = new PlayerNotifier();
        private List<IQueueObserver> Observers = new List<IQueueObserver>();

        private readonly IPlayerRepository _playerRepository; 

        private int MatchID = 1;

        public GameService(IPlayerRepository playerRepository)
        {
            Observers.Add(Notifier);
            _playerRepository = playerRepository;
        }

        public List<string> GetMessages(int playerId)
        {
            return Notifier.TakeMessages(playerId);
        }

        private MatchResponse ToResponse(Match match)
        {
            return new MatchResponse
            {
                MatchID = match.ID,
                MatchType = match.GetMatchType(),
                Player1 = match.Player1.Nickname,
                Player2 = match.Player2.Nickname
            };
        }

        public MatchResponse JoinMatch(int playerId, string matchType)
        {
            Player player = _playerRepository.GetPlayerById(playerId);
            if (player == null)
                throw new PlayerNotFoundException("The player does not exist");


            Queue<Player> selectedQueue;

            if (matchType.ToLower() == "ranked")
                selectedQueue = RankedQueue;
            else if (matchType.ToLower() == "casual")
                selectedQueue = CasualQueue;
            else
                throw new IncorrectMatchTypeException("Invalid match type");


            selectedQueue.Enqueue(player);

            if (selectedQueue.Count < 2)
            {
                foreach (IQueueObserver observer in Observers)
                {
                    observer.PlayerIsWaiting(player);
                }
                return null;
            }

            Player p1 = selectedQueue.Dequeue();
            Player p2 = selectedQueue.Dequeue();

            Match match = MatchFactory.CreateMatch(matchType, p1, p2);

            match.ID = MatchID++;

            ActiveMatches.Add(match.ID, match);

            foreach (IQueueObserver observer in Observers)
            {
                observer.MatchFound(match);
            }

            return ToResponse(match);
        }

        public MatchResponse StartMatch(int id)
        {
            Match match;
            if (ActiveMatches.ContainsKey(id))
                match = ActiveMatches[id];
            else
                throw new IncorrectMatchIdException("Incorrect match id");

            match.Start();

            return ToResponse(match);
        }

        public void MakeMove(int id, string pos)
        {
            Match match;
            if (ActiveMatches.ContainsKey(id))
                match = ActiveMatches[id];
            else
                throw new IncorrectMatchIdException("Incorrect match id");

            bool result;

            try
            {
                result = match.NewGame.MakeMove(pos);
            }
            catch (Exception e)
            {
                result = false;
            }
            if (!result)
                throw new InvalidMoveException("Invalid Move! Try again");

            if (result && match.NewGame.GameStatus)
            {
                match.End();
            }

        }

        public bool GameIsOver(int id)
        {
            Match match;
            if (ActiveMatches.ContainsKey(id))
                match = ActiveMatches[id];
            else
                throw new IncorrectMatchIdException("Incorrect match id");

            return match.NewGame.GameStatus;
        }


    }
}