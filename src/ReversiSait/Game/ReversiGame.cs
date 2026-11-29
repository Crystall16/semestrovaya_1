using System.Text.Json;

namespace ReversiSait.Game;

public class ReversiGame : IGame
{
    public const int Size = 8;

    private static readonly (int dr, int dc)[] Directions =
    {
        (-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)
    };

    public class State
    {
        public int[][] Board { get; set; } = CreateStartBoard();
        public int CurrentPlayer { get; set; } = 1;
        public bool IsFinished { get; set; }
        public int Winner { get; set; }
        public string Note { get; set; } = "";
    }

    private State _s = new();

    public string Title => "Реверси";
    public int Rows => Size;
    public int Cols => Size;
    public int CurrentPlayer => _s.CurrentPlayer;
    public bool IsFinished => _s.IsFinished;
    public int Winner => _s.Winner;
    public string Note => _s.Note;

    public int MinPlayers => 2;
    public int MaxPlayers => 2;

    public void SetPlayers(int count)
    {
        if (count != 2) throw new ArgumentException("В обычной Реверси играют двое.");
    }

    public string GetColorName(int player) => player == 1 ? "чёрные" : "белые";

    public static int[][] CreateStartBoard()
    {
        var board = new int[Size][];
        for (int r = 0; r < Size; r++) board[r] = new int[Size];
        board[3][3] = 2; board[3][4] = 1;
        board[4][3] = 1; board[4][4] = 2;
        return board;
    }

    public int GetCell(int row, int col) => _s.Board[row][col];

    public int GetScore(int player) => _s.Board.Sum(r => r.Count(cell => cell == player));

    public bool IsLegalMove(int row, int col) =>
        !_s.IsFinished && GetFlips(row, col, _s.CurrentPlayer).Count > 0;

    public string? MakeMove(int row, int col)
    {
        if (_s.IsFinished) return "Партия уже окончена.";
        if (!Inside(row, col)) return "Такой клетки нет.";
        if (_s.Board[row][col] != 0) return "Клетка уже занята.";

        int player = _s.CurrentPlayer;
        var flips = GetFlips(row, col, player);
        if (flips.Count == 0) return "Так ходить нельзя: ход должен перевернуть хотя бы одну фишку соперника.";

        _s.Board[row][col] = player;
        foreach (var (r, c) in flips)
            _s.Board[r][c] = player;

        int opponent = 3 - player;
        _s.Note = "";
        if (HasMoves(opponent))
        {
            _s.CurrentPlayer = opponent;
        }
        else if (HasMoves(player))
        {
            _s.Note = $"У игрока {opponent} нет ходов — он пропускает ход.";
        }
        else
        {
            _s.IsFinished = true;
            int black = GetScore(1), white = GetScore(2);
            _s.Winner = black > white ? 1 : white > black ? 2 : 0;
        }
        return null;
    }

    private List<(int, int)> GetFlips(int row, int col, int player)
    {
        var result = new List<(int, int)>();
        if (!Inside(row, col) || _s.Board[row][col] != 0) return result;

        foreach (var (dr, dc) in Directions)
        {
            var line = new List<(int, int)>();
            int r = row + dr, c = col + dc;
            while (Inside(r, c) && _s.Board[r][c] == 3 - player)
            {
                line.Add((r, c));
                r += dr; c += dc;
            }
            if (line.Count > 0 && Inside(r, c) && _s.Board[r][c] == player)
                result.AddRange(line);
        }
        return result;
    }

    private bool HasMoves(int player)
    {
        for (int r = 0; r < Size; r++)
            for (int c = 0; c < Size; c++)
                if (GetFlips(r, c, player).Count > 0) return true;
        return false;
    }

    private static bool Inside(int r, int c) => r >= 0 && r < Size && c >= 0 && c < Size;

    public string ToJson() => JsonSerializer.Serialize(_s);

    public void LoadJson(string json) => _s = JsonSerializer.Deserialize<State>(json) ?? new State();
}
