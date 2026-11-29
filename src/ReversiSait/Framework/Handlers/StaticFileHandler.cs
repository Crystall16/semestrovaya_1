using System.Net;
using ReversiSait.Framework.Http;

namespace ReversiSait.Framework.Handlers;

public class StaticFileHandler : Handler
{
    private readonly string _root;

    public StaticFileHandler(string root)
    {
        _root = Path.GetFullPath(root);
    }

    public override async Task HandleRequest(HttpListenerContext context)
    {
        string relative = (context.Request.Url?.AbsolutePath ?? "/").TrimStart('/');
        string fullPath = Path.GetFullPath(Path.Combine(_root, relative));

        bool ok = context.Request.HttpMethod == "GET" && relative != ""
                  && fullPath.StartsWith(_root) && File.Exists(fullPath);
        if (!ok)
        {
            await PassNext(context);
            return;
        }

        byte[] bytes = await File.ReadAllBytesAsync(fullPath);
        await ResponseWriter.WriteBytes(context.Response, 200, GetContentType(fullPath), bytes);
    }

    private static string GetContentType(string path) => Path.GetExtension(path).ToLower() switch
    {
        ".css" => "text/css; charset=utf-8",
        ".js" => "text/javascript; charset=utf-8",
        ".html" => "text/html; charset=utf-8",
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".svg" => "image/svg+xml",
        ".ico" => "image/x-icon",
        ".woff2" => "font/woff2",
        ".txt" => "text/plain; charset=utf-8",
        _ => "application/octet-stream"
    };
}
