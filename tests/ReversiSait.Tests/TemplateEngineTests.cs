using ReversiSait.Framework.Template;

namespace ReversiSait.Tests;

public class TemplateEngineTests
{
    private readonly TemplateEngine _engine = new();

    [Fact]
    public void InsertsVariable()
    {
        Assert.Equal("Привет, Осень!", _engine.Render("Привет, ${Name}!", new { Name = "Осень" }));
    }

    [Fact]
    public void EscapesHtml_ButRawDoesNot()
    {
        var model = new { Text = "<b>x</b>" };
        Assert.Equal("&lt;b&gt;x&lt;/b&gt;", _engine.Render("${Text}", model));
        Assert.Equal("<b>x</b>", _engine.Render("$raw{Text}", model));
    }

    [Fact]
    public void NestedProperty()
    {
        var model = new { User = new { Login = "admin" } };
        Assert.Equal("admin", _engine.Render("${User.Login}", model));
    }

    [Fact]
    public void IfElse()
    {
        const string t = "$if(Ok)да$elseнет$endif";
        Assert.Equal("да", _engine.Render(t, new { Ok = true }));
        Assert.Equal("нет", _engine.Render(t, new { Ok = false }));
        Assert.Equal("да", _engine.Render("$if(Role == admin)да$endif", new { Role = "admin" }));
        Assert.Equal("пусто", _engine.Render("$if(!Name)пусто$endif", new { Name = "" }));
    }

    [Fact]
    public void ForeachWithNestedIf()
    {
        var model = new { Items = new[] { new { N = 1, Big = false }, new { N = 2, Big = true } } };
        string result = _engine.Render("$foreach(i in Items)[${i.N}$if(i.Big)!$endif]$endfor", model);
        Assert.Equal("[1][2!]", result);
    }

    [Fact]
    public void UnclosedBlock_Throws()
    {
        Assert.Throws<FormatException>(() => _engine.Render("$if(A) без конца", new { A = true }));
    }
}
