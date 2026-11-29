using System.Text.Json;
using ReversiSait.Game;

namespace ReversiSait.Tests;

public class ExtendedReversiTests
{
    private static IGame FromCells(int players, int current, params (int r, int c, int p)[] cells)
    {
        var state = new ExtendedReversiGame.State { PlayerCount = players, CurrentPlayer = current };
        state.Board = Enumerable.Range(0, 8).Select(_ => new int[8]).ToArray();
        foreach (var (r, c, p) in cells) state.Board[r][c] = p;
        IGame game = new ExtendedReversiGame();
        game.LoadJson(JsonSerializer.Serialize(state));
        return game;
    }

    [Fact]
    public void FactoryChoosesGameByName()
    {
        Assert.IsType<ExtendedReversiGame>(GameFactory.Create("ReversiExtended"));
        Assert.IsType<ReversiGame>(GameFactory.Create("Reversi"));
        Assert.IsType<ReversiGame>(GameFactory.Create("опечатка"));
    }

    [Fact]
    public void StartPosition_ThreeAndFourPlayers()
    {
        IGame four = new ExtendedReversiGame();
        four.SetPlayers(4);
        Assert.Equal(new[] { 1, 2, 3, 4 }, new[] { four.GetCell(3, 3), four.GetCell(3, 4), four.GetCell(4, 4), four.GetCell(4, 3) });

        IGame three = new ExtendedReversiGame();
        three.SetPlayers(3);
        Assert.Equal(0, three.GetCell(4, 3));
        Assert.Equal(1, three.GetScore(3));

        Assert.Throws<ArgumentException>(() => new ExtendedReversiGame().SetPlayers(2));
    }

    [Fact]
    public void CaptureFlipsDiscsOfDifferentColors()
    {
        IGame game = FromCells(3, 1, (0, 0, 1), (0, 1, 2), (0, 2, 3), (5, 5, 2));
        Assert.Null(game.MakeMove(0, 3));
        Assert.Equal(1, game.GetCell(0, 1));
        Assert.Equal(1, game.GetCell(0, 2));
        Assert.Equal(2, game.CurrentPlayer);
    }

    [Fact]
    public void CaptureIsMandatory_OtherwiseAnyNeighbourCell()
    {
        IGame game = FromCells(3, 1, (0, 0, 1), (0, 1, 2), (5, 5, 2));
        Assert.False(game.IsLegalMove(5, 4));
        Assert.NotNull(game.MakeMove(5, 4));

        IGame free = FromCells(3, 1, (3, 3, 2));
        Assert.True(free.IsLegalMove(2, 2));
        Assert.False(free.IsLegalMove(0, 0));
        Assert.Null(free.MakeMove(2, 2));
    }

    [Fact]
    public void TurnsGoInCircle_ThreePlayers()
    {
        IGame game = FromCells(3, 3, (3, 3, 1));
        Assert.Null(game.MakeMove(3, 4));
        Assert.Equal(1, game.CurrentPlayer);
    }

    [Fact]
    public void GameEndsWhenBoardIsFull_WinnerByCount()
    {
        var cells = new List<(int, int, int)>();
        for (int r = 0; r < 8; r++)
            for (int c = 0; c < 8; c++)
                if (!(r == 0 && c == 0)) cells.Add((r, c, 4));
        IGame game = FromCells(4, 1, cells.ToArray());
        Assert.Null(game.MakeMove(0, 0));
        Assert.True(game.IsFinished);
        Assert.Equal(4, game.Winner);
    }
}
