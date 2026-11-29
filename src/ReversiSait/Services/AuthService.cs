using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using ReversiSait.Models;
using ReversiSait.Repositories;

namespace ReversiSait.Services;

public static class AuthService
{
    private const string CookieName = "sid";
    private static readonly ConcurrentDictionary<string, int> Sessions = new();

    public static string HashPassword(string login, string password)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(login + ":" + password));
        return Convert.ToHexString(hash).ToLower();
    }

    public static void SignIn(HttpListenerResponse response, User user)
    {
        string sessionId = Guid.NewGuid().ToString("N");
        Sessions[sessionId] = user.Id;
        response.AppendHeader("Set-Cookie", $"{CookieName}={sessionId}; Path=/; HttpOnly");
    }

    public static void SignOut(HttpListenerRequest request, HttpListenerResponse response)
    {
        string? sessionId = request.Cookies[CookieName]?.Value;
        if (sessionId != null) Sessions.TryRemove(sessionId, out _);
        response.AppendHeader("Set-Cookie", $"{CookieName}=; Path=/; Max-Age=0");
    }

    public static User? GetCurrentUser(HttpListenerRequest request)
    {
        string? sessionId = request.Cookies[CookieName]?.Value;
        if (sessionId == null || !Sessions.TryGetValue(sessionId, out int userId))
            return null;
        return new UserRepository().GetById(userId);
    }
}
