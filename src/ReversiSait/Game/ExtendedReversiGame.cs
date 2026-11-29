using System.Text.Json;

namespace ReversiSait.Game;

public class ExtendedReversiGame : IGame
{
    public const int Size = 8;

    private static readonly string[] Colors = { "", "чёрные", "белые", "красные", "синие" };

    private static readonly (int dr, int dc)[] Directions =
    {
        (-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)
    };

    public class State
    {
        public int[][] Board { get; set; } = CreateStartBoard(4);
        public int PlayerCount { get; set; } = 4;
        public int CurrentPlayer { get; set; } = 1;
        public bool IsFinished { get; set; }
        public int Winner { get; set; }
        public string Note { get; set; } = "";
    }

    private State _s = new();

    public string Title => "Реверси на 3–4 игроков";
    public int Rows => Size;
    public int Cols => Size;
    public int CurrentPlayer => _s.CurrentPlayer;
    public bool IsFinished => _s.IsFinished;
    public int Winner => _s.Winner;
    public string Note => _s.Note;
    public int MinPlayers => 3;
    public int MaxPlayers => 4;

    public static int[][] CreateStartBoard(int players)
    {
        var board = new int[Size][];
        for (int r = 0; r < Size; r++) board[r] = new int[Size];
        board[3][3] = 1;
        board[3][4] = 2;
        board[4][4] = 3;
        if (players == 4) board[4][3] = 4;
        return board;
    }

    public void SetPlayers(int count)
    {
        if (count < MinPlayers || count > MaxPlayers)
            throw new ArgumentException("В расширенной Реверси играют 3 или 4 человека.");
        _s = new State { PlayerCount = count, Board = CreateStartBoard(count) };
    }

    public string GetColorName(int player) => player >= 1 && player < Colors.Length ? Colors[player] : "";

    public int GetCell(int row, int col) => _s.Board[row][col];

    public int GetScore(int player) => _s.Board.Sum(r => r.Count(cell => cell == player));

    public bool IsLegalMove(int row, int col)
    {
        if (_s.IsFinished || !Inside(row, col) || _s.Board[row][col] != 0) return false;
        if (HasCaptureMove(_s.CurrentPlayer)) return GetFlips(row, col, _s.CurrentPlayer).Count > 0;
        return HasNeighbour(row, col);
    }

    public string? MakeMove(int row, int col)
    {
        if (_s.IsFinished) return "Партия уже окончена.";
        if (!Inside(row, col)) return "Такой клетки нет.";
        if (_s.Board[row][col] != 0) return "Клетка уже занята.";
        if (!IsLegalMove(row, col))
            return HasCaptureMove(_s.CurrentPlayer)
                ? "Есть ход с захватом — нужно ходить так, чтобы перевернуть чужие фишки."
                : "Ставить фишку можно только рядом с уже стоящими фишками.";

        int player = _s.CurrentPlayer;
        var flips = GetFlips(row, col, player);
        _s.Board[row][col] = player;
        foreach (var (r, c) in flips)
            _s.Board[r][c] = player;
        _s.Note = "";

        if (_s.Board.All(r => r.All(cell => cell != 0)))
        {
            _s.IsFinished = true;
            _s.Winner = FindWinner();
        }
        else
        {
            _s.CurrentPlayer = player % _s.PlayerCount + 1;
        }
        return null;
    }

    private int FindWinner()
    {
        int best = Enumerable.Range(1, _s.PlayerCount).Max(p => GetScore(p));
        var leaders = Enumerable.Range(1, _s.PlayerCount).Where(p => GetScore(p) == best).ToList();
        return leaders.Count == 1 ? leaders[0] : 0;
    }

    private List<(int, int)> GetFlips(int row, int col, int player)
    {
        var result = new List<(int, int)>();
        if (!Inside(row, col) || _s.Board[row][col] != 0) return result;

        foreach (var (dr, dc) in Directions)
        {
            var line = new List<(int, int)>();
            int r = row + dr, c = col + dc;
            while (Inside(r, c) && _s.Board[r][c] != 0 && _s.Board[r][c] != player)
            {
                line.Add((r, c));
                r += dr; c += dc;
            }
            if (line.Count > 0 && Inside(r, c) && _s.Board[r][c] == player)
                result.AddRange(line);
        }
        return result;
    }

    private bool HasCaptureMove(int player)
    {
        for (int r = 0; r < Size; r++)
            for (int c = 0; c < Size; c++)
                if (GetFlips(r, c, player).Count > 0) return true;
        return false;
    }

    private bool HasNeighbour(int row, int col) =>
        Directions.Any(d => Inside(row + d.dr, col + d.dc) && _s.Board[row + d.dr][col + d.dc] != 0);

    private static bool Inside(int r, int c) => r >= 0 && r < Size && c >= 0 && c < Size;

    public string ToJson() => JsonSerializer.Serialize(_s);
    public void LoadJson(string json) => _s = JsonSerializer.Deserialize<State>(json) ?? new State();
}
