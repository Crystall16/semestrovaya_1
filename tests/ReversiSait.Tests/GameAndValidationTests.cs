using ReversiSait.Game;
using ReversiSait.Services;

namespace ReversiSait.Tests;

public class GameAndValidationTests
{
    private static IGame FromCells(params (int r, int c, int p)[] cells)
    {
        var state = new ReversiGame.State();
        state.Board = Enumerable.Range(0, 8).Select(_ => new int[8]).ToArray();
        foreach (var (r, c, p) in cells) state.Board[r][c] = p;
        IGame game = new ReversiGame();
        game.LoadJson(System.Text.Json.JsonSerializer.Serialize(state));
        return game;
    }

    [Fact]
    public void Reversi_StartPosition()
    {
        IGame game = new ReversiGame();
        Assert.Equal(2, game.GetCell(3, 3));
        Assert.Equal(1, game.GetCell(3, 4));
        Assert.Equal(1, game.GetCell(4, 3));
        Assert.Equal(2, game.GetCell(4, 4));
        Assert.Equal(1, game.CurrentPlayer);
        Assert.Equal(2, game.GetScore(1));
        Assert.True(game.IsLegalMove(2, 3));
        Assert.False(game.IsLegalMove(0, 0));
    }

    [Fact]
    public void Reversi_MoveFlipsDisc_AndPassesTurn()
    {
        IGame game = new ReversiGame();
        Assert.Null(game.MakeMove(2, 3));
        Assert.Equal(1, game.GetCell(3, 3));
        Assert.Equal(4, game.GetScore(1));
        Assert.Equal(1, game.GetScore(2));
        Assert.Equal(2, game.CurrentPlayer);
    }

    [Fact]
    public void Reversi_IllegalMoves_AreRejected()
    {
        IGame game = new ReversiGame();
        Assert.NotNull(game.MakeMove(0, 0));
        Assert.NotNull(game.MakeMove(3, 3));
        Assert.NotNull(game.MakeMove(8, 8));
        Assert.Equal(1, game.CurrentPlayer);

        IGame copy = new ReversiGame();
        copy.LoadJson(game.ToJson());
        Assert.Equal(2, copy.GetCell(4, 4));
    }

    [Fact]
    public void Reversi_PassWhenOpponentHasNoMoves()
    {
        IGame game = FromCells((0, 0, 1), (0, 1, 2), (7, 0, 1), (7, 1, 2));
        Assert.Null(game.MakeMove(0, 2));
        Assert.False(game.IsFinished);
        Assert.Equal(1, game.CurrentPlayer);
        Assert.NotEqual("", game.Note);
    }

    [Fact]
    public void Reversi_EndsWhenNobodyCanMove()
    {
        IGame game = FromCells((0, 0, 1), (0, 1, 2));
        Assert.Null(game.MakeMove(0, 2));
        Assert.True(game.IsFinished);
        Assert.Equal(1, game.Winner);
        Assert.Equal(3, game.GetScore(1));
        Assert.Equal(0, game.GetScore(2));
    }

    [Theory]
    [InlineData("admin", true)]
    [InlineData("a b", false)]
    [InlineData("ab", false)]
    public void LoginRegex(string login, bool valid) => Assert.Equal(valid, Validator.CheckLogin(login) == null);

    [Theory]
    [InlineData("abc123", true)]
    [InlineData("abcdef", false)]
    [InlineData("12345", false)]
    public void PasswordRegex(string password, bool valid) => Assert.Equal(valid, Validator.CheckPassword(password) == null);

    [Theory]
    [InlineData("Осень", true)]
    [InlineData("<script>", false)]
    public void NameRegex(string name, bool valid) => Assert.Equal(valid, Validator.CheckName(name, "Имя") == null);
}
