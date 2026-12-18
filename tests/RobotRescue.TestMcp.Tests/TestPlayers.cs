using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Solver;

namespace RobotRescue.TestMcp.Tests;

/// <summary>What a player did with one puzzle.</summary>
internal sealed record PlayedPuzzle(int Number, int Moves, string LastReply);

/// <summary>
/// Test-players that play Home Rock through the MCP test interface the way an AI agent would, and
/// see only what the tools say. They have no AI in them and they are deterministic: the same server
/// gives the same game every time.
/// </summary>
internal static class TestPlayers
{
    private const int MaxPuzzles = 20;
    private const int MaxMovesPerPuzzle = 60;

    /// <summary>
    /// Reads the grid text of each puzzle, rebuilds the puzzle from it, lets the core solver choose
    /// the moves and plays them. Goes on until the server says every robot is rescued.
    /// </summary>
    public static async Task<List<PlayedPuzzle>> PlayWithSolver(McpHarness server)
    {
        var played = new List<PlayedPuzzle>();
        while (played.Count < MaxPuzzles)
        {
            var started = await server.CallAsync("start_puzzle");
            if (started.StartsWith("Error: every robot is rescued", StringComparison.Ordinal))
            {
                return played;
            }
            Assert.StartsWith("Started puzzle", started);

            var definition = PuzzleDefinition.Parse(GridRows(started));
            var solution = PuzzleSolver.Solve(definition);
            Assert.True(solution.IsSolvable, "the puzzle rebuilt from the text should be solvable");

            var reply = "";
            foreach (var move in solution.Moves)
            {
                reply = await server.CallAsync("move", new() { ["direction"] = move.ToString().ToLowerInvariant() });
                Assert.DoesNotContain("Error", reply);
            }
            played.Add(new PlayedPuzzle(PuzzleNumber(started), solution.Moves.Count, reply));
        }
        throw new InvalidOperationException("The server kept offering puzzles.");
    }

    /// <summary>Plays only by asking for a hint and making the move it names, until each puzzle is solved.</summary>
    public static async Task<List<PlayedPuzzle>> PlayWithHints(McpHarness server)
    {
        var played = new List<PlayedPuzzle>();
        while (played.Count < MaxPuzzles)
        {
            var started = await server.CallAsync("start_puzzle");
            if (started.StartsWith("Error: every robot is rescued", StringComparison.Ordinal))
            {
                return played;
            }

            var moves = 0;
            var reply = "";
            while (!reply.Contains("Puzzle solved", StringComparison.Ordinal))
            {
                Assert.True(moves < MaxMovesPerPuzzle, "following the hints should solve the puzzle");
                var hint = await server.CallAsync("get_hint");
                Assert.StartsWith("Hint: move ", hint);

                var direction = hint["Hint: move ".Length..].TrimEnd('.');
                reply = await server.CallAsync("move", new() { ["direction"] = direction });
                Assert.DoesNotContain("Error", reply);
                moves++;
            }
            played.Add(new PlayedPuzzle(PuzzleNumber(started), moves, reply));
        }
        throw new InvalidOperationException("The server kept offering puzzles.");
    }

    /// <summary>The rows of the grid in a reply, read from its text and nothing else.</summary>
    public static string[] GridRows(string reply)
    {
        var lines = reply.Split('\n');
        var header = Array.FindIndex(lines, l => l.StartsWith("Grid ", StringComparison.Ordinal));
        Assert.True(header >= 0, "the reply should contain a grid");

        var size = lines[header]["Grid ".Length..].Split(',')[0].Split('x');
        var height = int.Parse(size[1]);
        return lines.Skip(header + 1).Take(height).ToArray();
    }

    private static int PuzzleNumber(string started) => int.Parse(started.Split(' ')[2]);
}
