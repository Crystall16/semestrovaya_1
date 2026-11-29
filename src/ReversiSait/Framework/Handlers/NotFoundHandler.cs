using System.Net;
using ReversiSait.Framework.Http;

namespace ReversiSait.Framework.Handlers;

public class NotFoundHandler : Handler
{
    public override Task HandleRequest(HttpListenerContext context)
    {
        return ResponseWriter.WriteText(context.Response, 404, "text/html; charset=utf-8",
            ResponseWriter.ErrorPage(404, "Страница не найдена."));
    }
}
