using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;
using MRP.Config;

namespace MRP.Repositories
{
    public class MediaRepository
    {
        //create media
        public int CreateMedia(
            int creatorUserId,
            string title,
            string? description,
            string mediaType,
            int? releaseYear,
            int? ageRestriction,
            IEnumerable<string> genres)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            const string mediaSql = @"
                INSERT INTO media
                    (creator_user_id, title, description, media_type, release_year, age_restriction)
                VALUES
                    (@creator, @title, @desc, @type, @year, @age)
                RETURNING id;
            ";

            int mediaId;
            using (var cmd = new NpgsqlCommand(mediaSql, conn))
            {
                cmd.Parameters.AddWithValue("@creator", creatorUserId);
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@desc", (object?)description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@type", mediaType);
                cmd.Parameters.AddWithValue("@year", (object?)releaseYear ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@age", (object?)ageRestriction ?? DBNull.Value);

                mediaId = (int)cmd.ExecuteScalar()!;
            }

            const string genreSql = @"
                INSERT INTO media_genres (media_id, genre)
                VALUES (@mediaId, @genre);
            ";

            foreach (var genre in genres)
            {
                using var cmd = new NpgsqlCommand(genreSql, conn);
                cmd.Parameters.AddWithValue("@mediaId", mediaId);
                cmd.Parameters.AddWithValue("@genre", genre);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return mediaId;
        }


        public void UpdateMedia(
            int mediaId,
            int userId,
            string title,
            string? description,
            string mediaType,
            int? releaseYear,
            int? ageRestriction,
            IEnumerable<string> genres)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            const string updateMediaSql = @"
                UPDATE media
                SET title = @title,
                    description = @desc,
                    media_type = @type,
                    release_year = @year,
                    age_restriction = @age
                WHERE id = @id AND creator_user_id = @user;
            ";

            using (var updateCmd = new NpgsqlCommand(updateMediaSql, conn))
            {
                updateCmd.Parameters.AddWithValue("@title", title);
                updateCmd.Parameters.AddWithValue("@desc", (object?)description ?? DBNull.Value);
                updateCmd.Parameters.AddWithValue("@type", mediaType);
                updateCmd.Parameters.AddWithValue("@year", (object?)releaseYear ?? DBNull.Value);
                updateCmd.Parameters.AddWithValue("@age", (object?)ageRestriction ?? DBNull.Value);
                updateCmd.Parameters.AddWithValue("@id", mediaId);
                updateCmd.Parameters.AddWithValue("@user", userId);

                if (updateCmd.ExecuteNonQuery() == 0)
                    throw new Exception("Media not found or not owned by user");
            }

            const string deleteGenresSql = @"
                DELETE FROM media_genres
                WHERE media_id = @mediaId;
            ";

            using (var deleteCmd = new NpgsqlCommand(deleteGenresSql, conn))
            {
                deleteCmd.Parameters.AddWithValue("@mediaId", mediaId);
                deleteCmd.ExecuteNonQuery();
            }

            const string insertGenreSql = @"
                INSERT INTO media_genres (media_id, genre)
                VALUES (@mediaId, @genre);
            ";

            foreach (var genre in genres)
            {
                using var insertCmd = new NpgsqlCommand(insertGenreSql, conn);
                insertCmd.Parameters.AddWithValue("@mediaId", mediaId);
                insertCmd.Parameters.AddWithValue("@genre", genre);
                insertCmd.ExecuteNonQuery();
            }

            tx.Commit();
        }



        //delete media
        public void DeleteMedia(int mediaId, int userId)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                DELETE FROM media
                WHERE id = @id AND creator_user_id = @user;
            ";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", mediaId);
            cmd.Parameters.AddWithValue("@user", userId);

            if (cmd.ExecuteNonQuery() == 0)
                throw new Exception("Media not found or not owned by user");
        }


        public object? GetById(int mediaId)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                SELECT
                    m.id,
                    m.title,
                    m.description,
                    m.media_type,
                    m.release_year,
                    m.age_restriction,
                    COALESCE(ar.average_rating, 0) AS rating
                FROM media m
                LEFT JOIN media_average_rating ar ON ar.media_id = m.id
                WHERE m.id = @id;
            ";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", mediaId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            return new
            {
                id = reader.GetInt32(0),
                title = reader.GetString(1),
                description = reader.IsDBNull(2) ? null : reader.GetString(2),
                mediaType = reader.GetString(3),
                releaseYear = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                ageRestriction = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                rating = reader.GetDouble(6)
            };
        }



        //search/filter media
        public IEnumerable<object> Search(
            string? title,
            string? genre,
            string? mediaType,
            int? releaseYear,
            int? ageRestriction,
            double? minRating,          //media Crud(x), rating -> like update , rating  avarge calculation, confirmation, comments requiere confirmation, search and filter media(x), 
            string? sortBy)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            var sql = new StringBuilder(@"
                SELECT DISTINCT
                    m.id,
                    m.title,
                    m.media_type,
                    m.release_year,
                    m.age_restriction,
                    COALESCE(ar.average_rating, 0) AS rating
                FROM media m
                LEFT JOIN media_genres g ON g.media_id = m.id
                LEFT JOIN media_average_rating ar ON ar.media_id = m.id
                WHERE 1=1
            ");

            using var cmd = new NpgsqlCommand();
            cmd.Connection = conn;

            if (!string.IsNullOrWhiteSpace(title))
            {
                sql.Append(" AND LOWER(m.title) LIKE LOWER(@title)");
                cmd.Parameters.AddWithValue("@title", $"%{title}%");
            }

            if (!string.IsNullOrWhiteSpace(genre))
            {
                sql.Append(" AND g.genre = @genre");
                cmd.Parameters.AddWithValue("@genre", genre);
            }

            if (!string.IsNullOrWhiteSpace(mediaType))
            {
                sql.Append(" AND m.media_type = @type");
                cmd.Parameters.AddWithValue("@type", mediaType);
            }

            if (releaseYear.HasValue)
            {
                sql.Append(" AND m.release_year = @year");
                cmd.Parameters.AddWithValue("@year", releaseYear.Value);
            }

            if (ageRestriction.HasValue)
            {
                sql.Append(" AND m.age_restriction <= @age");
                cmd.Parameters.AddWithValue("@age", ageRestriction.Value);
            }

            if (minRating.HasValue)
            {
                sql.Append(" AND COALESCE(ar.average_rating, 0) >= @rating");
                cmd.Parameters.AddWithValue("@rating", minRating.Value);
            }

            sql.Append(sortBy switch
            {
                "title" => " ORDER BY m.title",
                "year" => " ORDER BY m.release_year DESC",
                "score" => " ORDER BY rating DESC",
                _ => ""
            });

            cmd.CommandText = sql.ToString();

            using var reader = cmd.ExecuteReader();
            var list = new List<object>();

            while (reader.Read())
            {
                list.Add(new
                {
                    id = reader.GetInt32(0),
                    title = reader.GetString(1),
                    mediaType = reader.GetString(2),
                    releaseYear = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3),
                    ageRestriction = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                    rating = reader.GetDouble(5)
                });
            }

            return list;
        }                   //media update fehlt
    }
}
