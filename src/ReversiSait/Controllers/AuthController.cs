using ReversiSait.Framework.Attributes;
using ReversiSait.Framework.Mvc;
using ReversiSait.Models;
using ReversiSait.Repositories;
using ReversiSait.Services;

namespace ReversiSait.Controllers;

[HttpController("auth")]
public class AuthController : Controller
{
    private readonly UserRepository _users = new();

    [Get("login")]
    public ActionResult LoginForm() => View("auth/login", "Вход", new { Error = "", Login = "" });

    [Post("login")]
    public ActionResult Login(string login, string password)
    {
        User? user = _users.FindByLogin(login);
        if (user == null || user.PasswordHash != AuthService.HashPassword(login, password))
            return View("auth/login", "Вход", new { Error = "Неверный логин или пароль.", Login = login });

        AuthService.SignIn(Context.Response, user);
        return Redirect(user.Role == "admin" ? "/admin" : "/");
    }

    [Post("logout")]
    public ActionResult Logout()
    {
        AuthService.SignOut(Context.Request, Context.Response);
        return Redirect("/");
    }
}
