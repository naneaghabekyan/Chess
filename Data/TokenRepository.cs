using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Models;

namespace Data
{
    public class TokenRepository
    {
        private DatabaseConnection db = new DatabaseConnection();

        public void AddToken(string value, int playerID)
        {
            using (SqlConnection connection = db.CreateConnection())
            {
                connection.Open();

                string query =@"Insert Into RefreshToken(TokenValue, PlayerID, Created, Expires)
                                Values (@value, @playerID, Getdate(), DateAdd(day, 7, GetDate()))";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@value", value);
                    command.Parameters.AddWithValue("@playerID", playerID);

                    command.ExecuteNonQuery();

                }
            }
        }

       
    }
}
