namespace ReversiSait.Framework.Handlers;

public static class Router
{
    public static bool TryMatch(string template, string path, Dictionary<string, string> values)
    {
        string[] t = template.Split('/', StringSplitOptions.RemoveEmptyEntries);
        string[] p = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (t.Length != p.Length)
            return false;

        for (int i = 0; i < t.Length; i++)
        {
            if (t[i].StartsWith('{') && t[i].EndsWith('}'))
                values[t[i].Trim('{', '}')] = Uri.UnescapeDataString(p[i]);
            else if (!t[i].Equals(p[i], StringComparison.OrdinalIgnoreCase))
                return false;
        }
        return true;
    }
}
