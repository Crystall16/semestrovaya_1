using ReversiSait.Framework.Attributes;
using ReversiSait.Framework.Mvc;
using ReversiSait.Game;
using ReversiSait.Repositories;

namespace ReversiSait.Controllers;

[HttpController]
public class HomeController : Controller
{
    [Get]
    public ActionResult Index()
    {
        var model = new
        {
            GameTitle = GameFactory.Create().Title,
            Sections = new DocSectionRepository().GetOrdered()
        };
        return View("home/index", "Главная", model);
    }
}
