using System;
using System.Collections.Generic;

public static class TokenService
{
    //token=username
    private static Dictionary<string, string> tokens = new();

    public static string CreateToken(string username)
    {
        string token = $"{username}-mrpToken";
        tokens[token] = username;
        return token;
    }

    public static bool IsValid(string token)
    {
        return tokens.ContainsKey(token);
    }

    public static string GetUser(string token)
    {
        return tokens[token];
    }
}
