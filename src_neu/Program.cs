using System;
using System.Net;
using MRP.Auth;
using MRP.Endpoints;
using MRP.Helpers;

namespace MRP
{
    class Program
    {
        static void Main(string[] args)
        {
            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8080/");
            listener.Start();

            Console.WriteLine("Server listening on http://localhost:8080");

            while (true)
            {
                var context = listener.GetContext();
                var request = context.Request;
                var response = context.Response;

                var rawPath = request.Url!.AbsolutePath;
                var path = rawPath == "/" ? rawPath : rawPath.TrimEnd('/');
                var method = request.HttpMethod;


                Console.WriteLine($"REQUEST: {method} {rawPath}");

                if (method == "POST" && path == "/api/users/register")
                {
                    new RegisterEndpoint().Handle(request, response);
                    continue;
                }

                if (method == "POST" && path == "/api/users/login")
                {
                    new LoginEndpoint().Handle(request, response);
                    continue;
                }

                if (!AuthHelper.TryAuthorize(request, response, out var username))
                {
                    continue;
                }

                if (!UserHelper.TryGetUserIdByUsername(username, out var userId))
                {
                    HttpResponseHelper.Error(response, 401, "Unauthorized");
                    continue;
                }



                if (path.StartsWith("/api/users/") && path.EndsWith("/profile"))
                {
                    var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

                    if (parts.Length == 4 && int.TryParse(parts[2], out _))
                    {
                        new ProfileEndpoint().Handle(request, response, userId);
                        continue;
                    }
                }

                // media/post/get/delete

                if (path == "/api/media" && (method == "POST" || method == "GET"))
                {
                    new MediaEndpoint().Handle(request, response, userId);
                    continue;
                }

                if (path.StartsWith("/api/media/") && (method == "GET" || method == "PUT" || method == "DELETE"))
                {
                    new MediaEndpoint().Handle(request, response, userId);
                    continue;
                }

                if (path.Contains("/rate") || path.StartsWith("/api/ratings"))
                {
                    new RatingEndpoint().Handle(request, response, userId);
                    continue;
                }

                // favorites
                if (path.EndsWith("/favorite") || path.EndsWith("/favorites"))
                {
                    new FavoriteEndpoint().Handle(request, response, userId);
                    continue;
                }

                // leaderboard
                if (path == "/api/leaderboard" && method == "GET")
                {
                    new LeaderboardEndpoint().Handle(request, response);
                    continue;
                }

                // recommendations
                if (path.Contains("/recommendations"))
                {
                    new RecommendationEndpoint().Handle(request, response, userId);
                    continue;
                }

                response.StatusCode = 404;
                response.Close();
            }
        }
    }
}
