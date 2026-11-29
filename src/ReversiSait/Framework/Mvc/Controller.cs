using System.Net;
using System.Text.Json;
using ReversiSait.Models;
using ReversiSait.Services;

namespace ReversiSait.Framework.Mvc;

public abstract class Controller
{
    public HttpListenerContext Context { get; set; } = null!;

    private User? _user;
    private bool _userLoaded;

    protected User? CurrentUser
    {
        get
        {
            if (!_userLoaded)
            {
                _user = AuthService.GetCurrentUser(Context.Request);
                _userLoaded = true;
            }
            return _user;
        }
    }

    protected bool IsAdmin => CurrentUser?.Role == "admin";

    protected ActionResult View(string view, string title, object model)
    {
        return new ActionResult { Body = ViewRenderer.Render(view, title, model, CurrentUser) };
    }

    protected ActionResult Json(object data)
    {
        return new ActionResult { ContentType = "application/json; charset=utf-8", Body = JsonSerializer.Serialize(data) };
    }

    protected ActionResult Redirect(string url) => new() { RedirectUrl = url };
}
