using System.Net;

namespace ReversiSait.Framework.Handlers;

public abstract class Handler
{
    public Handler? Successor { get; set; }

    public abstract Task HandleRequest(HttpListenerContext context);

    protected Task PassNext(HttpListenerContext context)
    {
        return Successor != null ? Successor.HandleRequest(context) : Task.CompletedTask;
    }
}
