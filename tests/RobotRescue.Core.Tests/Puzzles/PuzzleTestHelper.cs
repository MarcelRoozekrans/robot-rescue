using RobotRescue.Core.Puzzles;

namespace RobotRescue.Core.Tests.Puzzles;

internal static class PuzzleTestHelper
{
    public static void AssertCrates(IEnumerable<Crate> actual, params Crate[] expected) =>
        Assert.Equal(expected, actual.ToArray());

    /// <summary>Plays a string of moves: U, D, L, R. Returns the game after the last move.</summary>
    public static PuzzleGame Play(string[] layout, string moves)
    {
        var game = new PuzzleGame(PuzzleDefinition.Parse(layout));
        foreach (var c in moves)
        {
            game.Move(c switch
            {
                'U' => Direction.Up,
                'D' => Direction.Down,
                'L' => Direction.Left,
                'R' => Direction.Right,
                _ => throw new ArgumentException($"Unknown move '{c}'."),
            });
        }
        return game;
    }
}
