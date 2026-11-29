using System.Text.Json;

namespace ReversiSait.Framework;

public class AppSettings
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 8888;
    public string ConnectionString { get; set; } = "";
    public string Game { get; set; } = "Reversi";

    public string Prefix => $"http://{Host}:{Port}/";

    public static AppSettings Current { get; set; } = new();

    public static AppSettings Load()
    {
        var settings = new AppSettings();
        string path = Path.Combine(AppContext.BaseDirectory, "settings.json");
        if (File.Exists(path))
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path), options) ?? settings;
        }
        return settings;
    }
}
