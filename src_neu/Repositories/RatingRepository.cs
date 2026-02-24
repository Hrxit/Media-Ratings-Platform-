using System;
using Npgsql;
using MRP.Config;

namespace MRP.Repositories
{
    public class RatingRepository
    {
        public void RateMedia(int mediaId, int userId, int stars, string? comment)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                INSERT INTO ratings (media_id, user_id, stars, comment)
                VALUES (@media, @user, @stars, @comment)
                ON CONFLICT (media_id, user_id)
                DO UPDATE SET
                    stars = EXCLUDED.stars,
                    comment = EXCLUDED.comment,
                    comment_confirmed = FALSE;
            ";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@media", mediaId);
            cmd.Parameters.AddWithValue("@user", userId);
            cmd.Parameters.AddWithValue("@stars", stars);
            cmd.Parameters.AddWithValue("@comment", (object?)comment ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public void UpdateRating(int ratingId, int userId, int stars, string? comment)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                UPDATE ratings
                SET stars = @stars,
                    comment = @comment,
                    comment_confirmed = FALSE
                WHERE id = @id AND user_id = @user;
            ";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", ratingId);
            cmd.Parameters.AddWithValue("@user", userId);
            cmd.Parameters.AddWithValue("@stars", stars);
            cmd.Parameters.AddWithValue("@comment", (object?)comment ?? DBNull.Value);

            if (cmd.ExecuteNonQuery() == 0)
                throw new Exception("Rating not found or not owned by user");
        }

        public void DeleteRating(int ratingId, int userId)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                DELETE FROM ratings
                WHERE id = @id AND user_id = @user;
            ";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", ratingId);
            cmd.Parameters.AddWithValue("@user", userId);

            if (cmd.ExecuteNonQuery() == 0)
                throw new Exception("Rating not found or not owned by user");
        }

        public void ConfirmComment(int ratingId, int userId)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                UPDATE ratings
                SET comment_confirmed = TRUE
                WHERE id = @id AND user_id = @user;
            ";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", ratingId);
            cmd.Parameters.AddWithValue("@user", userId);

            if (cmd.ExecuteNonQuery() == 0)
                throw new Exception("Rating not found or not owned by user");
        }

        public void LikeRating(int ratingId, int userId)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                INSERT INTO rating_likes (rating_id, user_id)
                VALUES (@rating, @user)
                ON CONFLICT DO NOTHING;
            ";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@rating", ratingId);
            cmd.Parameters.AddWithValue("@user", userId);

            cmd.ExecuteNonQuery();
        }
    }
}
