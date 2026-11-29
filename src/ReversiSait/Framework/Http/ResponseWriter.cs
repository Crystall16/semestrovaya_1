using System.Net;
using System.Text;

namespace ReversiSait.Framework.Http;

public static class ResponseWriter
{
    public static async Task WriteText(HttpListenerResponse response, int status, string contentType, string body)
    {
        byte[] buffer = Encoding.UTF8.GetBytes(body);
        await WriteBytes(response, status, contentType, buffer);
    }

    public static async Task WriteBytes(HttpListenerResponse response, int status, string contentType, byte[] buffer)
    {
        response.StatusCode = status;
        response.ContentType = contentType;
        response.ContentLength64 = buffer.Length;
        await response.OutputStream.WriteAsync(buffer);
        response.Close();
    }

    public static void Redirect(HttpListenerResponse response, string url)
    {
        response.StatusCode = 302;
        response.RedirectLocation = url;
        response.Close();
    }

    public static string ErrorPage(int status, string message)
    {
        string safe = WebUtility.HtmlEncode(message);
        return $"""
            <!DOCTYPE html>
            <html lang="ru"><head><meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <script>if (localStorage.theme === 'dark') document.documentElement.classList.add('dark');</script>
            <title>Ошибка {status}</title><link rel="stylesheet" href="/css/site.css"></head>
            <body><main class="container error-page">
            <h1>Ошибка {status}</h1>
            <p>{safe}</p>
            <p><a class="button" href="/">На главную</a></p>
            </main></body></html>
            """;
    }
}
