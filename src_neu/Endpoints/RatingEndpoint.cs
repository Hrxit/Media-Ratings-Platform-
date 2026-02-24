using System;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using Npgsql;
using MRP.Repositories;

namespace MRP.Endpoints
{
    public class RatingEndpoint
    {
        private readonly RatingRepository _repo = new RatingRepository();
        private readonly MediaRepository _mediaRepo = new MediaRepository();
        public void Handle(HttpListenerRequest request, HttpListenerResponse response, int userId)
        {
            try
            {
                var path = request.Url!.AbsolutePath.TrimEnd('/');

                if (request.HttpMethod == "POST" && path.EndsWith("/rate"))
                {
                    HandleRate(request, response, userId);
                    return;
                }

                if (request.HttpMethod == "PUT")
                {
                    int ratingId = ParsePathInt(request, ^1);
                    HandleRate(request, response, userId, ratingId);
                    return;
                }

                if (request.HttpMethod == "DELETE")
                {
                    int ratingId = ParsePathInt(request, ^1);
                    _repo.DeleteRating(ratingId, userId);
                    response.StatusCode = 204;
                    response.Close();
                    return;
                }

                if (request.HttpMethod == "POST" && path.EndsWith("/confirm"))
                {
                    int ratingId = ParsePathInt(request, ^2);
                    _repo.ConfirmComment(ratingId, userId);
                    response.StatusCode = 200;
                    response.Close();
                    return;
                }

                if (request.HttpMethod == "POST" && path.EndsWith("/like"))
                {
                    int ratingId = ParsePathInt(request, ^2);
                    _repo.LikeRating(ratingId, userId);
                    response.StatusCode = 200;
                    response.Close();
                    return;
                }

                response.StatusCode = 405;
                response.Close();
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                SendJson(response, 404, new { error = "Media or rating not found" });
            }
            catch (Exception ex) when (ex.Message.Contains("not found or not owned", StringComparison.OrdinalIgnoreCase))
            {
                SendJson(response, 404, new { error = ex.Message });
            }

            catch (Exception ex)
            {
                SendJson(response, 400, new { error = ex.Message });
            }
        }

        private void HandleRate(HttpListenerRequest request, HttpListenerResponse response, int userId, int? ratingId = null)
        {
            var body = new StreamReader(request.InputStream).ReadToEnd();
            var data = JsonConvert.DeserializeObject<RateRequest>(body);

            if (data == null || data.Stars < 1 || data.Stars > 5)
            {
                SendJson(response, 400, new { error = "Invalid rating data" });
                return;
            }

            if (ratingId.HasValue)
            {
                _repo.UpdateRating(ratingId.Value, userId, data.Stars, data.Comment);
                response.StatusCode = 200;
                response.Close();
                return;
            }

            int mediaId = ParsePathInt(request, ^2);
            if (_mediaRepo.GetById(mediaId) == null)
            {
                SendJson(response, 404, new { error = "Media not found" });
                return;
            }

            _repo.RateMedia(mediaId, userId, data.Stars, data.Comment);
            response.StatusCode = 200;
            response.Close();
        }


        private static int ParsePathInt(HttpListenerRequest request, Index fromEndIndex)
        {
            var part = request.Url!.Segments[fromEndIndex].Trim('/');
            if (!int.TryParse(part, out var value))
                throw new Exception($"Invalid path id '{part}'");

            return value;
        }



        private void SendJson(HttpListenerResponse response, int code, object payload)
        {
            var json = JsonConvert.SerializeObject(payload);
            var buffer = Encoding.UTF8.GetBytes(json);

            response.StatusCode = code;
            response.ContentType = "application/json";
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.Close();
        }

        private class RateRequest
        {
            public int Stars { get; set; }
            public string? Comment { get; set; }
        }
    }
}
