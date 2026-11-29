using System.Collections;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace ReversiSait.Framework.Template;

public class TemplateEngine
{
    private static readonly Regex TagRegex = new(
        @"\$if\s*\((?<cond>[^)]*)\)|\$else|\$endif|\$foreach\s*\(\s*(?<var>\w+)\s+in\s+(?<list>[\w.]+)\s*\)|\$endfor");

    private static readonly Regex VarRegex = new(@"\$(?<raw>raw)?\{\s*(?<path>[\w.]+)\s*\}");

    public string Render(string template, object? model)
    {
        return RenderBlock(template, new Scope(model, new Dictionary<string, object?>()));
    }

    private string RenderBlock(string text, Scope scope)
    {
        var result = new StringBuilder();
        int pos = 0;
        while (true)
        {
            Match tag = TagRegex.Match(text, pos);
            if (!tag.Success)
            {
                result.Append(ReplaceVariables(text.Substring(pos), scope));
                return result.ToString();
            }

            result.Append(ReplaceVariables(text.Substring(pos, tag.Index - pos), scope));

            if (!tag.Value.StartsWith("$if") && !tag.Value.StartsWith("$foreach"))
                throw new FormatException($"Лишний тег {tag.Value} в шаблоне");

            var (elseTag, endTag) = FindEnd(text, tag);
            int bodyStart = tag.Index + tag.Length;

            if (tag.Value.StartsWith("$if"))
            {
                bool condition = Evaluate(tag.Groups["cond"].Value, scope);
                string thenPart = text.Substring(bodyStart, (elseTag?.Index ?? endTag.Index) - bodyStart);
                string elsePart = elseTag == null ? "" :
                    text.Substring(elseTag.Index + elseTag.Length, endTag.Index - elseTag.Index - elseTag.Length);
                result.Append(RenderBlock(condition ? thenPart : elsePart, scope));
            }
            else
            {
                string body = text.Substring(bodyStart, endTag.Index - bodyStart);
                if (GetValue(tag.Groups["list"].Value, scope) is IEnumerable items and not string)
                {
                    foreach (object? item in items)
                        result.Append(RenderBlock(body, scope.With(tag.Groups["var"].Value, item)));
                }
            }
            pos = endTag.Index + endTag.Length;
        }
    }

    private static (Match? elseTag, Match endTag) FindEnd(string text, Match open)
    {
        int depth = 1;
        Match? elseTag = null;
        Match tag = open.NextMatch();
        while (tag.Success)
        {
            if (tag.Value.StartsWith("$if") || tag.Value.StartsWith("$foreach")) depth++;
            else if (tag.Value == "$endif" || tag.Value == "$endfor") depth--;
            else if (tag.Value == "$else" && depth == 1) elseTag = tag;

            if (depth == 0) return (elseTag, tag);
            tag = tag.NextMatch();
        }
        throw new FormatException($"Не закрыт блок {open.Value} в шаблоне");
    }

    private static string ReplaceVariables(string text, Scope scope)
    {
        return VarRegex.Replace(text, m =>
        {
            string value = Format(GetValue(m.Groups["path"].Value, scope));
            return m.Groups["raw"].Success ? value : WebUtility.HtmlEncode(value);
        });
    }

    private static string Format(object? value) => value switch
    {
        null => "",
        DateTime date => date.ToString("dd.MM.yyyy HH:mm"),
        _ => value.ToString() ?? ""
    };

    private static bool Evaluate(string condition, Scope scope)
    {
        condition = condition.Trim();
        if (condition.Contains("=="))
        {
            string[] parts = condition.Split("==", 2);
            string right = parts[1].Trim().Trim('"', '\'');
            return Format(GetValue(parts[0].Trim(), scope)) == right;
        }
        if (condition.StartsWith('!'))
            return !IsTrue(GetValue(condition.Substring(1).Trim(), scope));
        return IsTrue(GetValue(condition, scope));
    }

    private static bool IsTrue(object? value) => value switch
    {
        null => false,
        bool b => b,
        int i => i != 0,
        string s => s != "",
        ICollection c => c.Count > 0,
        _ => true
    };

    public static object? GetValue(string path, Scope scope)
    {
        string[] parts = path.Split('.');
        object? current = scope.Variables.TryGetValue(parts[0], out object? loopValue)
            ? loopValue
            : GetProperty(scope.Model, parts[0]);

        for (int i = 1; i < parts.Length; i++)
            current = GetProperty(current, parts[i]);
        return current;
    }

    private static object? GetProperty(object? obj, string name)
    {
        if (obj == null) return null;
        if (obj is IDictionary dict) return dict.Contains(name) ? dict[name] : null;
        var prop = obj.GetType().GetProperty(name);
        return prop?.GetValue(obj);
    }

    public record Scope(object? Model, Dictionary<string, object?> Variables)
    {
        public Scope With(string name, object? value)
        {
            var vars = new Dictionary<string, object?>(Variables) { [name] = value };
            return this with { Variables = vars };
        }
    }
}
