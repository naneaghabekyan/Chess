using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using Data;
using Microsoft.Data.SqlClient;
using Models;

namespace Chess.Data.Repositories
{
    public class TokenRepository
    {
        private DatabaseConnection db = new DatabaseConnection();

        public void AddRefreshToken(string value, int playerID)
        {
            using (SqlConnection connection = db.CreateConnection())
            {
                connection.Open();

                string query = @"Insert Into RefreshToken(TokenValue, PlayerID, Created, Expires,Revoked)
                                Values (@value, @playerID, Getdate(), DateAdd(day, 7, GetDate()), 0)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@value", value);
                    command.Parameters.AddWithValue("@playerID", playerID);

                    command.ExecuteNonQuery();

                }
            }
        }

        public void UpdateToken(string value, int id)
        {
            using (SqlConnection connection = db.CreateConnection())
            {
                connection.Open();

                string query = @"Update RefreshToken
                                 Set TokenValue=@value
                                 Where PlayerID=@id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@value", value);
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();

                }
            }
        }

        public Player CheckRefreshToken(string value)
        {
            using (SqlConnection connection = db.CreateConnection())
            {
                connection.Open();

                string query = @"Select r.PlayerID, p.Nickname
                                 From RefreshToken r
                                 Join Players p On p.PlayerID=r.PlayerID
                                 Where r.TokenValue=@value And
                                       r.Expires > GetDate() And
                                       r.Revoked = 0";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@value", value);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Player response = new Player();

                            response.Id = (int)reader["PlayerID"];
                            response.Nickname = reader["Nickname"].ToString();

                            return response;
                        }

                        return null;
                    }

                }
            }
        }

    }
}
