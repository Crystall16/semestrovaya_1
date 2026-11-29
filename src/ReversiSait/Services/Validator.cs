using System.Text.RegularExpressions;

namespace ReversiSait.Services;

public static class Validator
{
    public static readonly Regex LoginRegex = new(@"^[a-zA-Z0-9_]{3,20}$");
    public static readonly Regex PasswordRegex = new(@"^(?=.*[A-Za-z])(?=.*\d).{6,50}$");
    public static readonly Regex NameRegex = new(@"^[A-Za-zА-Яа-яЁё0-9 _-]{2,20}$");

    public static string? CheckLogin(string login) =>
        LoginRegex.IsMatch(login) ? null : "Логин: 3–20 символов, латиница, цифры или _.";

    public static string? CheckPassword(string password) =>
        PasswordRegex.IsMatch(password) ? null : "Пароль: 6–50 символов, хотя бы одна буква и одна цифра.";

    public static string? CheckName(string name, string field) =>
        NameRegex.IsMatch(name) ? null : $"{field}: 2–20 символов (буквы, цифры, пробел, _ или -).";

    public static string? CheckLength(string text, string field, int min, int max) =>
        text.Trim().Length >= min && text.Length <= max ? null : $"{field}: от {min} до {max} символов.";

    public static string? CheckRange(int value, string field, int min, int max) =>
        value >= min && value <= max ? null : $"{field}: число от {min} до {max}.";

    public static string? Join(params string?[] errors)
    {
        var list = errors.Where(e => e != null).ToList();
        return list.Count == 0 ? null : string.Join(" ", list);
    }
}
