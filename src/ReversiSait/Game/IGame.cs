namespace ReversiSait.Game;

public interface IGame
{
    string Title { get; }
    int Rows { get; }
    int Cols { get; }
    int CurrentPlayer { get; }
    bool IsFinished { get; }
    int Winner { get; }

    int MinPlayers { get; }
    int MaxPlayers { get; }

    void SetPlayers(int count);

    string GetColorName(int player);

    int GetCell(int row, int col);

    bool IsLegalMove(int row, int col);

    int GetScore(int player);

    string Note { get; }

    string? MakeMove(int row, int col);

    string ToJson();
    void LoadJson(string json);
}
