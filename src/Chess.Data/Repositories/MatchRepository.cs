using Microsoft.Data.SqlClient;
using Models;
using Data;
using Chess.Domain.Responses;
using Chess.Data.Interfaces;

namespace Chess.Data.Repositories
{
    public class MatchRepository : IMatchRepository
    {
        private DatabaseConnection db = new DatabaseConnection();

        public int AddMatch(string type, DateTime startTime, DateTime endTime)
        {
            using (SqlConnection connection = db.CreateConnection())
            {
                connection.Open();

                string query = "INSERT INTO Matches (MatchType, StartTime, EndTime) OUTPUT INSERTED.MatchId VALUES (@type, @stime, @etime)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@type", type);
                    command.Parameters.AddWithValue("@stime", startTime);
                    command.Parameters.AddWithValue("@etime", endTime);

                    return (int)command.ExecuteScalar();
                }
            }
        }

        public void AddMatchPlayer(int matchId, int playerId, string result)
        {
            using (SqlConnection connection = db.CreateConnection())
            {
                connection.Open();

                string query = "INSERT INTO MatchPlayers (MatchId, PlayerId, Result) VALUES (@matchId, @playerId, @result)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@matchId", matchId);
                    command.Parameters.AddWithValue("@playerId", playerId);
                    command.Parameters.AddWithValue("@result", result);

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<MatchHistoryResponse> GetMatchHistory()
        {
            List<MatchHistoryResponse> history = new List<MatchHistoryResponse>();
            using (SqlConnection connection = db.CreateConnection())
            {
                connection.Open();

                string query = @"SELECT m.MatchType, m.StartTime, m.EndTime, p.Nickname 
                                 FROM Matches m
                                 Join MatchPlayers mp On mp.MatchId = m.MatchId
                                 Join Players p On p.PlayerId = mp.PlayerId
                                 Where mp.Result = 'Win'";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        MatchHistoryResponse temp = new MatchHistoryResponse();

                        temp.MatchType = reader["MatchType"].ToString();
                        temp.StartTime = (DateTime)reader["StartTime"];
                        temp.EndTime = (DateTime)reader["EndTime"];
                        temp.Winner = reader["Nickname"].ToString();

                        history.Add(temp);

                    }
                    return history;
                }
            }
        }


        public List<LeaderboardResponse> GetLeaderBoard()
        {
            List<LeaderboardResponse> players = new List<LeaderboardResponse>();


            using (SqlConnection connaction = db.CreateConnection())
            {
                connaction.Open();
                string query = "Select Nickname,Rank From Players Order By Rank Desc";

                using (SqlCommand command = new SqlCommand(query, connaction))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        LeaderboardResponse temp = new LeaderboardResponse();

        
                        temp.Nickname = reader["Nickname"].ToString();
                        temp.Rank = (int)reader["Rank"];

                        players.Add(temp);

                    }

                }

            }
            return players;
        }
    }
}
