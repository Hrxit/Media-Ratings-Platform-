using System.Net;
using MRP.Helpers;

namespace MRP.Auth
{
    public static class AuthHelper
    {
        public static bool TryAuthorize(
            HttpListenerRequest request,
            HttpListenerResponse response,
            out string username)
        {
            username = null!;

            var header = request.Headers["Authorization"];
            if (string.IsNullOrWhiteSpace(header))
            {
                HttpResponseHelper.Error(response, 401, "Unauthorized");
                return false;
            }

            var parts = header.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2 || !parts[0].Equals("Bearer", StringComparison.OrdinalIgnoreCase))
            {
                HttpResponseHelper.Error(response, 401, "Unauthorized");
                return false;
            }

            var token = parts[1].Trim().Trim('"');


            if (!AuthTokenStore.TryGetUsername(token, out username))
            {
                HttpResponseHelper.Error(response, 401, "Unauthorized");
                return false;
            }

            return true;
        }
    }
}
