using ReversiSait.Framework.Template;
using ReversiSait.Models;

namespace ReversiSait.Framework.Mvc;

public static class ViewRenderer
{
    private static readonly TemplateEngine Engine = new();

    public static string ViewsFolder { get; set; } = Path.Combine(AppContext.BaseDirectory, "Views");

    public static string Render(string view, string title, object model, User? user)
    {
        string body = Engine.Render(File.ReadAllText(Path.Combine(ViewsFolder, view + ".html")), model);
        var layoutModel = new
        {
            Title = title,
            Body = body,
            User = user,
            IsAdmin = user?.Role == "admin"
        };
        return Engine.Render(File.ReadAllText(Path.Combine(ViewsFolder, "layout.html")), layoutModel);
    }
}
