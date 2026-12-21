using System.Collections.Generic;
using Chess.Application.GameLogic;
using Chess.Application.Interfaces;
using Models;

namespace Chess.Application.Services.GameService
{
    public class PlayerNotifier : IQueueObserver
    {
        private Dictionary<int, List<string>> Messages = new Dictionary<int, List<string>>();

        private void AddMessage(int playerId, string text)
        {
            if (!Messages.ContainsKey(playerId))
                Messages.Add(playerId, new List<string>());

            Messages[playerId].Add(text);
        }

        public List<string> TakeMessages(int playerId)
        {
            if (!Messages.ContainsKey(playerId))
                return new List<string>();

            List<string> result = Messages[playerId];
            Messages.Remove(playerId);
            return result;
        }

        public void PlayerIsWaiting(Player player)
        {
            AddMessage(player.Id, "You are in the queue. Wait for an opponent.");
        }

        public void MatchFound(Match match)
        {
            AddMessage(match.Player1.Id, "Match found! Match id: " + match.ID + ", opponent: " + match.Player2.Nickname);
            AddMessage(match.Player2.Id, "Match found! Match id: " + match.ID + ", opponent: " + match.Player1.Nickname);
        }
    }
}