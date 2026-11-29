using ReversiSait.Framework;
using ReversiSait.Framework.Attributes;
using ReversiSait.Framework.Http;
using ReversiSait.Framework.Mvc;
using ReversiSait.Game;
using ReversiSait.Models;
using ReversiSait.Repositories;
using ReversiSait.Services;

namespace ReversiSait.Controllers;

[HttpController("game")]
public class GameController : Controller
{
    private readonly MatchRepository _matches = new();

    [Get]
    public ActionResult Index() => ShowIndex(null, new string[4]);

    [Post("start")]
    public ActionResult Start(string player1, string player2, string player3, string player4)
    {
        IGame game = GameFactory.Create();
        string[] all = { player1, player2, player3, player4 };

        var names = all.Take(game.MaxPlayers).Select(n => n.Trim()).Where(n => n != "").ToList();

        var errors = names.Select((n, i) => Validator.CheckName(n, $"Игрок {i + 1}")).ToList();
        if (names.Count < game.MinPlayers)
            errors.Add($"Нужно ввести имена минимум {game.MinPlayers} игроков.");
        string? error = Validator.Join(errors.ToArray());
        if (error != null)
            return ShowIndex(error, all);

        game.SetPlayers(names.Count);

        var match = new Match
        {
            Player1Name = names[0],
            Player2Name = names[1],
            Player3Name = names.ElementAtOrDefault(2),
            Player4Name = names.ElementAtOrDefault(3),
            Game = GameFactory.NormalizeName(AppSettings.Current.Game),
            StateJson = game.ToJson(),
            Code = Guid.NewGuid().ToString("N"),
            UserId = CurrentUser?.Id
        };
        _matches.Add(match);
        return Redirect($"/game/{match.Code}");
    }

    [Get("{code}")]
    public ActionResult Play(string code)
    {
        Match match = Load(code);
        IGame game = GameFactory.Create(match.Game);
        string[] names = Names(match);
        var players = names.Select((n, i) => new { Name = n, Color = game.GetColorName(i + 1), Number = i + 1 }).ToList();
        var model = new { Match = match, Title = game.Title, Players = players, State = ClientState(match) };
        return View("game/play", "Партия", model);
    }

    [Post("{code}/move")]
    public ActionResult Move(string code, int row, int col)
    {
        Match match = Load(code);
        IGame game = GameFactory.Create(match.Game);
        game.LoadJson(match.StateJson);

        string? error = game.MakeMove(row, col);
        if (error == null)
        {
            match.StateJson = game.ToJson();
            if (game.IsFinished)
            {
                match.Status = "finished";
                match.Winner = game.Winner > 0 ? Names(match)[game.Winner - 1] : "Ничья";
            }
            _matches.Update(match);
        }
        return Json(new { ok = error == null, error, state = ClientState(match) });
    }

    private Match Load(string code) => _matches.FindByCode(code) ?? throw new HttpException(404, "Партия не найдена.");

    private static string[] Names(Match match) =>
        new[] { match.Player1Name, match.Player2Name, match.Player3Name, match.Player4Name }
            .Where(n => !string.IsNullOrEmpty(n)).Select(n => n!).ToArray();

    private ActionResult ShowIndex(string? error, string?[] values)
    {
        IGame game = GameFactory.Create();
        var fields = Enumerable.Range(1, game.MaxPlayers).Select(i => new
        {
            Name = "player" + i,
            Label = $"Игрок {i} ({game.GetColorName(i)})",
            Value = values[i - 1] ?? "",
            Required = i <= game.MinPlayers
        }).ToList();
        var model = new
        {
            Error = error,
            Title = game.Title,
            PlayersText = game.MinPlayers == game.MaxPlayers ? $"{game.MinPlayers}" : $"{game.MinPlayers}–{game.MaxPlayers}",
            Fields = fields,
            Matches = _matches.GetRecent()
        };
        return View("game/index", "Играть", model);
    }

    private static string ClientState(Match match)
    {
        IGame game = GameFactory.Create(match.Game);
        game.LoadJson(match.StateJson);
        string[] names = Names(match);
        var board = new int[game.Rows][];
        var legal = new List<int[]>();
        for (int r = 0; r < game.Rows; r++)
        {
            board[r] = new int[game.Cols];
            for (int c = 0; c < game.Cols; c++)
            {
                board[r][c] = game.GetCell(r, c);
                if (game.IsLegalMove(r, c)) legal.Add(new[] { r, c });
            }
        }
        var state = new
        {
            board,
            legal,
            scores = Enumerable.Range(1, names.Length).Select(p => game.GetScore(p)).ToArray(),
            colors = Enumerable.Range(1, names.Length).Select(p => game.GetColorName(p)).ToArray(),
            currentPlayer = game.CurrentPlayer,
            isFinished = game.IsFinished,
            winner = game.Winner,
            note = game.Note,
            players = names
        };
        return System.Text.Json.JsonSerializer.Serialize(state);
    }
}
