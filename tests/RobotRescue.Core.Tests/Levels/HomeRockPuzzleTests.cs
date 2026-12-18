using RobotRescue.Core.Levels;
using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Solver;

namespace RobotRescue.Core.Tests.Levels;

public class HomeRockPuzzleTests
{
    private static IReadOnlyList<NamedPuzzle> Puzzles => HomeRockPuzzles.All;

    [Fact]
    public void Every_puzzle_file_parses()
    {
        var failures = new List<string>();
        foreach (var file in HomeRockPuzzles.Files)
        {
            try
            {
                LevelLoader.Parse(file.Json, file.FileName);
            }
            catch (FormatException e)
            {
                failures.Add(e.Message);
            }
        }

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
        Assert.NotEmpty(HomeRockPuzzles.Files);
    }

    [Fact]
    public void Home_Rock_has_10_puzzles_with_unique_names_in_numbered_files()
    {
        Assert.Equal(10, Puzzles.Count);
        Assert.Equal(Puzzles.Count, Puzzles.Select(p => p.Name).Distinct().Count());
        Assert.Equal(
            HomeRockPuzzles.Files.Select(f => f.FileName).OrderBy(n => n, StringComparer.Ordinal),
            HomeRockPuzzles.Files.Select(f => f.FileName));
        for (var i = 0; i < HomeRockPuzzles.Files.Count; i++)
        {
            Assert.StartsWith($"{i + 1:00}-", HomeRockPuzzles.Files[i].FileName);
        }
    }

    [Fact]
    public void Solving_all_puzzles_in_order_rescues_5_different_robots()
    {
        var rescued = new List<string>();
        for (var i = 0; i < Puzzles.Count; i++)
        {
            var solution = PuzzleSolver.Solve(Puzzles[i].Definition);
            Assert.True(solution.IsSolvable, Puzzles[i].Name);

            var isLastOfItsRobot = i == Puzzles.Count - 1 || Puzzles[i + 1].RobotKey != Puzzles[i].RobotKey;
            if (isLastOfItsRobot)
            {
                rescued.Add(Puzzles[i].RobotKey);
            }
        }

        Assert.Equal(5, rescued.Count);
        Assert.Equal(5, rescued.Distinct().Count());
    }

    [Fact]
    public void The_robots_follow_each_other_in_order_so_every_robot_is_rescued_by_neighbouring_puzzles()
    {
        // robot-1, robot-1, robot-2 ... never robot-1 again after another robot
        var order = Puzzles.Select(p => p.RobotKey).Distinct().ToList();
        Assert.Equal(["robot-1", "robot-2", "robot-3", "robot-4", "robot-5"], order);
    }

    [Fact]
    public void Every_puzzle_is_solvable_fits_7_by_7_and_needs_at_most_15_moves()
    {
        var failures = PuzzleCheck.RunAll(Puzzles).Where(r => !r.Passes).Select(r => r.ToString()).ToList();

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
    }

    [Fact]
    public void Each_puzzle_adds_at_most_one_element_that_no_earlier_puzzle_had()
    {
        var seen = new HashSet<PuzzleElement>();
        foreach (var puzzle in Puzzles)
        {
            var added = PuzzleElements.Of(puzzle.Definition).Where(e => !seen.Contains(e)).ToList();

            Assert.True(added.Count <= 1, $"{puzzle.Name} adds {string.Join(", ", added)}.");
            seen.UnionWith(added);
        }
    }

    [Fact]
    public void The_first_puzzle_has_no_crates_doors_fog_or_second_robot()
    {
        Assert.Empty(PuzzleElements.Of(Puzzles[0].Definition));
    }

    [Fact]
    public void The_five_elements_are_each_introduced_once_in_order()
    {
        var introduced = new List<PuzzleElement>();
        var seen = new HashSet<PuzzleElement>();
        foreach (var puzzle in Puzzles)
        {
            foreach (var element in PuzzleElements.Of(puzzle.Definition).Where(seen.Add))
            {
                introduced.Add(element);
            }
        }

        Assert.Equal(
            [PuzzleElement.Crate, PuzzleElement.Door, PuzzleElement.HeavyCrate, PuzzleElement.FogAndLamp, PuzzleElement.SecondRobot],
            introduced);
    }

    [Fact]
    public void The_first_puzzle_of_each_pair_ends_at_a_gate_and_the_second_at_its_robot()
    {
        for (var i = 0; i < Puzzles.Count; i += 2)
        {
            Assert.Equal(Puzzles[i].RobotKey, Puzzles[i + 1].RobotKey);
            Assert.True(Puzzles[i].Definition.EndsAtGate, Puzzles[i].Name);
            Assert.False(Puzzles[i + 1].Definition.EndsAtGate, Puzzles[i + 1].Name);
        }
        Assert.Equal(2, Puzzles[^1].Definition.Robots.Length);
    }

    [Theory]
    [InlineData(1, new string[0], 4)]
    [InlineData(2, new string[0], 8)]
    [InlineData(3, new[] { "push" }, 6)]
    [InlineData(4, new[] { "push" }, 10)]
    [InlineData(5, new[] { "push", "door" }, 10)]
    [InlineData(6, new[] { "push", "door" }, 14)]
    [InlineData(7, new[] { "push", "heavy" }, 12)]
    [InlineData(8, new[] { "push", "heavy" }, 14)]
    [InlineData(9, new[] { "push", "lamp" }, 11)]
    [InlineData(10, new[] { "push", "door", "lamp" }, 15)]
    public void Each_puzzle_needs_what_the_spec_says_and_takes_its_shortest_number_of_moves(int number, string[] needs, int shortest)
    {
        var puzzle = Puzzles[number - 1];

        Assert.Equal(needs, puzzle.Needs.Select(n => n.ToString().ToLowerInvariant()));
        Assert.Equal(shortest, PuzzleSolver.Solve(puzzle.Definition).Moves.Count);
    }

    [Fact]
    public void The_level_files_hold_exactly_the_grids_of_the_spec_in_its_order()
    {
        var spec = SpecGrids.Read(Path.Combine(RobotRescue.Core.Tests.Translations.RepoPaths.Root, "docs", "specs", "home-rock-in-ten-puzzles-one-pair-per-robot.md"));

        Assert.Equal(["1A", "1B", "2A", "2B", "3A", "3B", "4A", "4B", "5A", "5B"], spec.Keys);
        Assert.Equal(spec.Values.Select(rows => string.Join("/", rows)), Puzzles.Select(p => string.Join("/", p.Definition.Rows)));
    }
}
