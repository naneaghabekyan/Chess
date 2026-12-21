using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Chess.Application.GameLogic;
using Chess.Application.Interfaces;
using Chess.Data.Repositories;
using Models;
using Chess.Application.Exceptions;

namespace Chess.Application.Services.GameService
{
    public class GameService
    {

        private Queue<Player> RankedQueue = new Queue<Player>();
        private Queue<Player> CasualQueue = new Queue<Player>();
        private PlayerRepository Players = new PlayerRepository();
        private Dictionary<int, Match> ActiveMatches = new Dictionary<int, Match>();
        private PlayerNotifier Notifier = new PlayerNotifier();
        private List<IQueueObserver> Observers = new List<IQueueObserver>();

        private int MatchID = 1;

        public GameService()
        {
            Observers.Add(Notifier);
        }

        public List<string> GetMessages(int playerId)
        {
            return Notifier.TakeMessages(playerId);
        }


        public Match JoinMatch(int playerId, string matchType)
        {
            Player player = Players.GetPlayerById(playerId);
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

            return match;
        }

        public Match StartMatch(int id)
        {
            Match match;
            if (ActiveMatches.ContainsKey(id))
                match = ActiveMatches[id];
            else
                throw new IncorrectMatchIdException("Incorrect match id");

            match.Start();

            return match;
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