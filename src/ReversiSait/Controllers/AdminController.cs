using ReversiSait.Framework.Attributes;
using ReversiSait.Framework.Http;
using ReversiSait.Framework.Mvc;
using ReversiSait.Models;
using ReversiSait.Repositories;
using ReversiSait.Services;

namespace ReversiSait.Controllers;

[HttpController("admin")]
public class AdminController : Controller
{
    private readonly DocSectionRepository _sections = new();
    private readonly CommentRepository _comments = new();

    private void RequireAdmin()
    {
        if (!IsAdmin) throw new HttpException(403, "Доступ только для администратора. Войдите под учётной записью admin.");
    }

    [Get]
    public ActionResult Index()
    {
        RequireAdmin();
        return View("admin/index", "Админка", new { Sections = _sections.GetOrdered(), Comments = _comments.GetAll() });
    }

    [Get("sections/new")]
    public ActionResult NewSection()
    {
        RequireAdmin();
        return SectionForm(new DocSection(), null);
    }

    [Get("sections/{id}")]
    public ActionResult EditSection(int id)
    {
        RequireAdmin();
        return SectionForm(_sections.GetById(id) ?? throw new HttpException(404, "Раздел не найден."), null);
    }

    [Post("sections/save")]
    public ActionResult SaveSection(int id, string title, string content, int sortOrder)
    {
        RequireAdmin();
        var section = id == 0 ? new DocSection() : _sections.GetById(id) ?? throw new HttpException(404, "Раздел не найден.");
        section.Title = title.Trim();
        section.Content = content;
        section.SortOrder = sortOrder;
        section.UpdatedAt = DateTime.Now;
        section.AuthorId = CurrentUser!.Id;

        string? error = Validator.Join(
            Validator.CheckLength(title, "Заголовок", 3, 200),
            Validator.CheckLength(content, "Текст", 1, 100000),
            Validator.CheckRange(sortOrder, "Порядок", 0, 1000));
        if (error != null)
            return SectionForm(section, error);

        if (id == 0) _sections.Add(section);
        else _sections.Update(section);
        return Redirect("/admin");
    }

    [Post("sections/{id}/delete")]
    public ActionResult DeleteSection(int id)
    {
        RequireAdmin();
        _sections.Delete(id);
        return Redirect("/admin");
    }

    private ActionResult SectionForm(DocSection section, string? error) =>
        View("admin/section_form", "Раздел", new { Section = section, Error = error });

    [Get("comments/{id}")]
    public ActionResult EditComment(int id)
    {
        RequireAdmin();
        return View("admin/comment_form", "Отзыв", new { Comment = LoadComment(id), Error = "" });
    }

    [Post("comments/{id}")]
    public ActionResult SaveComment(int id, string text, int rating)
    {
        RequireAdmin();
        Comment comment = LoadComment(id);
        comment.Text = text.Trim();
        comment.Rating = rating;

        string? error = Validator.Join(
            Validator.CheckLength(text, "Текст отзыва", 3, 500),
            Validator.CheckRange(rating, "Оценка", 1, 5));
        if (error != null)
            return View("admin/comment_form", "Отзыв", new { Comment = comment, Error = error });

        _comments.Update(comment);
        return Redirect("/admin");
    }

    [Post("comments/{id}/delete")]
    public ActionResult DeleteComment(int id)
    {
        RequireAdmin();
        _comments.Delete(id);
        return Redirect("/admin");
    }

    private Comment LoadComment(int id) => _comments.GetById(id) ?? throw new HttpException(404, "Отзыв не найден.");
}
