using System.Net;
using ReversiSait.Framework.Http;

namespace ReversiSait.Framework.Mvc;

public class ActionResult
{
    public int StatusCode { get; set; } = 200;
    public string ContentType { get; set; } = "text/html; charset=utf-8";
    public string Body { get; set; } = "";
    public string? RedirectUrl { get; set; }

    public Task ExecuteAsync(HttpListenerResponse response)
    {
        if (RedirectUrl != null)
        {
            ResponseWriter.Redirect(response, RedirectUrl);
            return Task.CompletedTask;
        }
        return ResponseWriter.WriteText(response, StatusCode, ContentType, Body);
    }
}
