using ReversiSait.Framework.Attributes;
using ReversiSait.Framework.Http;
using ReversiSait.Framework.Mvc;
using ReversiSait.Models;
using ReversiSait.Repositories;
using ReversiSait.Services;

namespace ReversiSait.Controllers;

[HttpController("docs")]
public class DocsController : Controller
{
    private readonly DocSectionRepository _sections = new();
    private readonly CommentRepository _comments = new();

    [Get]
    public ActionResult Index()
    {
        return View("docs/index", "Документация", new { Sections = _sections.GetOrdered() });
    }

    [Get("{id}")]
    public ActionResult Section(int id)
    {
        return ShowSection(id, null, CurrentUser?.Login ?? "", "", 5);
    }

    [Post("{id}/comment")]
    public ActionResult AddComment(int id, string authorName, string text, int rating)
    {
        string? error = Validator.Join(
            Validator.CheckName(authorName, "Имя"),
            Validator.CheckLength(text, "Текст отзыва", 3, 500),
            Validator.CheckRange(rating, "Оценка", 1, 5));
        if (error != null)
            return ShowSection(id, error, authorName, text, rating);

        _comments.Add(new Comment
        {
            SectionId = id,
            UserId = CurrentUser?.Id,
            AuthorName = authorName.Trim(),
            Text = text.Trim(),
            Rating = rating
        });
        return Redirect($"/docs/{id}");
    }

    private ActionResult ShowSection(int id, string? error, string authorName, string text, int rating)
    {
        DocSection section = _sections.GetById(id) ?? throw new HttpException(404, "Раздел не найден.");
        var model = new
        {
            Section = section,
            Sections = _sections.GetOrdered(),
            Comments = _comments.GetBySection(id),
            Error = error,
            AuthorName = authorName,
            Text = text,
            Rating = rating
        };
        return View("docs/section", section.Title, model);
    }
}
