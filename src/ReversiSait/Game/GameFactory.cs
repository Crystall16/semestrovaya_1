namespace ReversiSait.Game;

public static class GameFactory
{
    public const string Reversi = "Reversi";
    public const string ReversiExtended = "ReversiExtended";

    public static IGame Create() => Create(Framework.AppSettings.Current.Game);

    public static IGame Create(string? name) => name switch
    {
        ReversiExtended => new ExtendedReversiGame(),
        _ => new ReversiGame()
    };

    public static string NormalizeName(string? name) => name == ReversiExtended ? ReversiExtended : Reversi;
}
