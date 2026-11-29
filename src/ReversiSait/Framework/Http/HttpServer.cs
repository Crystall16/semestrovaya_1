using System.Net;
using ReversiSait.Framework.Handlers;

namespace ReversiSait.Framework.Http;

public class HttpServer
{
    private readonly HttpListener _listener = new();
    private readonly Handler _chain;

    public HttpServer(string prefix, Handler chain)
    {
        _listener.Prefixes.Add(prefix);
        _chain = chain;
    }

    public void Start() => _listener.Start();

    public void Stop() => _listener.Close();

    public async Task RunAsync()
    {
        Start();
        while (_listener.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (Exception)
            {
                if (!_listener.IsListening) break;
                continue;
            }
            _ = Task.Run(() => ProcessAsync(context));
        }
    }

    public async Task ProcessAsync(HttpListenerContext context)
    {
        try
        {
            await _chain.HandleRequest(context);
        }
        catch (Exception ex)
        {
            int status = ex is HttpException httpEx ? httpEx.StatusCode : 500;
            string message = ex is HttpException ? ex.Message : "Внутренняя ошибка сервера. Попробуйте позже.";
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Ошибка {status} {context.Request.Url}: {ex.Message}");
            try
            {
                await ResponseWriter.WriteText(context.Response, status, "text/html; charset=utf-8",
                    ResponseWriter.ErrorPage(status, message));
            }
            catch {}
        }
    }
}
