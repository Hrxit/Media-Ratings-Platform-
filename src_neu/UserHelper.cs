using Npgsql;
using MRP.Config;

namespace MRP.Helpers
{
    public static class UserHelper
    {
        public static bool TryGetUserIdByUsername(string username, out int userId)  
        {
            userId = 0;
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = "SELECT id FROM users WHERE username = @username;";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username);

            var result = cmd.ExecuteScalar();
            if (result == null)
                return false;

            userId = (int)result;
            return true;
        }

        public static int GetUserIdByUsername(string username)
        {
            if (!TryGetUserIdByUsername(username, out var userId))

                throw new Exception("User not found");

            return userId;
        }
    }
}
