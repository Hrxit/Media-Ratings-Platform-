using System;
using System.Collections.Generic;

namespace MRP.Auth
{
    public static class AuthTokenStore
    {
        // token -> username
        private static readonly Dictionary<string, string> _tokens = new();

        // erstellt token und speichert ihn
        public static string CreateToken(string username)
        {
            var token = $"{username}-mrpToken";
            _tokens[token] = username;
            return token;
        }

        // überprüft token
        public static bool TryGetUsername(string token, out string username)
        {
            return _tokens.TryGetValue(token, out username!);
        }

        public static void Clear()
        {
            _tokens.Clear();
        }
    }
}
