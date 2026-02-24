using System;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using MRP.Repositories;

namespace MRP.Endpoints
{
    public class FavoriteEndpoint
    {
        private readonly FavoriteRepository _repo = new FavoriteRepository();

        public void Handle(HttpListenerRequest request, HttpListenerResponse response, int userId)
        {
            try
            {
                if (request.HttpMethod == "POST")
                {
                    int mediaId = ParseMediaIdFromPath(request);
                    _repo.AddFavorite(userId, mediaId);
                    response.StatusCode = 200;
                    response.Close();
                    return;
                }

                if (request.HttpMethod == "DELETE")
                {
                    int mediaId = ParseMediaIdFromPath(request);
                    _repo.RemoveFavorite(userId, mediaId);
                    response.StatusCode = 204;
                    response.Close();
                    return;
                }

                if (request.HttpMethod == "GET")
                {
                    var favorites = _repo.GetFavorites(userId);
                    SendJson(response, 200, favorites);
                    return;
                }

                response.StatusCode = 405;
                response.Close();
            }
            catch (Exception ex)
            {
                SendJson(response, 400, new { error = ex.Message });
            }
        }
        private static int ParseMediaIdFromPath(HttpListenerRequest request)
        {
            var segments = request.Url!.Segments;
            for (var i = segments.Length - 1; i >= 0; i--)
            {
                var part = segments[i].Trim('/');
                if (int.TryParse(part, out var value))
                    return value;
            }

            throw new Exception("Invalid path id");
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
    }
}
