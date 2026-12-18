using RobotRescue.Core.Levels;
using RobotRescue.Core.Station;
using RobotRescue.TestMcp;

namespace RobotRescue.TestMcp.Tests;

public class TestPlayerTests
{
    private static async Task AssertEveryRoomIsOpen(McpHarness server)
    {
        var station = await server.CallAsync("get_station");
        var rooms = StationRooms.Order;

        Assert.Equal(5, rooms.Count);
        for (var i = 0; i < rooms.Count; i++)
        {
            Assert.Contains($"{i + 1}. {rooms[i]}: open, robot robot-{i + 1}", station);
        }
        Assert.Contains("Home Rock complete: yes.", station);
        Assert.DoesNotContain("closed", station);
    }

    [Fact]
    public async Task A_solver_player_solves_every_puzzle_through_the_test_interface_and_opens_all_five_rooms()
    {
        await using var server = await McpHarness.StartAsync();

        var played = await TestPlayers.PlayWithSolver(server);

        Assert.Equal(Enumerable.Range(1, HomeRockPuzzles.All.Count), played.Select(p => p.Number));
        Assert.All(played, p => Assert.Contains("Puzzle solved.", p.LastReply));
        await AssertEveryRoomIsOpen(server);
    }

    [Fact]
    public async Task The_solver_player_uses_the_shortest_solution_of_each_puzzle()
    {
        await using var server = await McpHarness.StartAsync();

        var played = await TestPlayers.PlayWithSolver(server);

        // The solver's own count for the puzzle as the core knows it, not as the player rebuilt it.
        var expected = HomeRockPuzzles.All.Select(p => RobotRescue.Core.Solver.PuzzleSolver.Solve(p.Definition).Moves.Count);
        Assert.Equal(expected, played.Select(p => p.Moves));
    }

    [Fact]
    public async Task A_hint_player_that_only_follows_hints_also_solves_every_puzzle_and_opens_all_five_rooms()
    {
        await using var server = await McpHarness.StartAsync();

        var played = await TestPlayers.PlayWithHints(server);

        Assert.Equal(HomeRockPuzzles.All.Count, played.Count);
        await AssertEveryRoomIsOpen(server);
    }

    [Fact]
    public async Task Following_the_hints_takes_as_many_moves_as_the_shortest_solution()
    {
        await using var server = await McpHarness.StartAsync();

        var hinted = await TestPlayers.PlayWithHints(server);

        var expected = HomeRockPuzzles.All.Select(p => RobotRescue.Core.Solver.PuzzleSolver.Solve(p.Definition).Moves.Count);
        Assert.Equal(expected, hinted.Select(p => p.Moves));
    }

    [Fact]
    public async Task The_grid_text_of_every_puzzle_is_enough_to_rebuild_the_puzzle()
    {
        await using var server = await McpHarness.StartAsync();

        for (var number = 1; number <= HomeRockPuzzles.All.Count; number++)
        {
            var original = HomeRockPuzzles.All[number - 1].Definition;
            var reply = await server.CallAsync("start_puzzle", new() { ["number"] = number });

            var rebuilt = RobotRescue.Core.Puzzles.PuzzleDefinition.Parse(TestPlayers.GridRows(reply));

            Assert.Equal(GridText.Render(original, original.StartState), GridText.Render(rebuilt, rebuilt.StartState));
        }
    }

    [Fact]
    public async Task The_station_is_empty_before_the_player_starts()
    {
        await using var server = await McpHarness.StartAsync();

        var station = await server.CallAsync("get_station");

        Assert.Contains("Rescued robots: none.", station);
        Assert.Contains("Home Rock complete: no.", station);
    }
}
