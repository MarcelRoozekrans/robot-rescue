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
    public void Home_Rock_has_at_least_8_puzzles_with_unique_names_in_numbered_files()
    {
        Assert.True(Puzzles.Count >= 8);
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
    public void Each_puzzle_adds_at_most_one_new_element_compared_with_the_puzzle_before()
    {
        for (var i = 1; i < Puzzles.Count; i++)
        {
            var added = Elements.Of(Puzzles[i].Definition).Except(Elements.Of(Puzzles[i - 1].Definition)).ToList();

            Assert.True(
                added.Count <= 1,
                $"{Puzzles[i].Name} adds {string.Join(", ", added)} compared with {Puzzles[i - 1].Name}.");
        }
    }

    [Fact]
    public void The_first_puzzle_has_no_crates_doors_or_second_robot()
    {
        Assert.Empty(Elements.Of(Puzzles[0].Definition));
    }

    [Fact]
    public void The_four_elements_are_each_introduced_once_in_order()
    {
        var introduced = new List<Element>();
        var seen = new HashSet<Element>();
        foreach (var puzzle in Puzzles)
        {
            foreach (var element in Elements.Of(puzzle.Definition).Where(seen.Add))
            {
                introduced.Add(element);
            }
        }

        Assert.Equal([Element.Crate, Element.Door, Element.HeavyCrate, Element.SecondRobot], introduced);
    }

    [Fact]
    public void The_shortest_solution_of_a_puzzle_uses_the_element_it_introduces()
    {
        var seen = new HashSet<Element>();
        foreach (var puzzle in Puzzles)
        {
            var usage = Usage.Of(puzzle.Definition);
            foreach (var element in Elements.Of(puzzle.Definition).Where(seen.Add))
            {
                var used = element switch
                {
                    Element.Crate => usage.Pushes > 0,
                    Element.Door => usage.DoorSquaresWalked > 0,
                    Element.HeavyCrate => usage.HeavyPushes > 0,
                    Element.SecondRobot => puzzle.Definition.Robots.Length >= 2,
                    _ => false,
                };
                Assert.True(used, $"{puzzle.Name} introduces {element} but its shortest solution does not need it.");
            }
        }
    }

    [Fact]
    public void A_puzzle_with_doors_cannot_be_solved_when_its_doors_are_walls()
    {
        foreach (var (name, rows) in RowsPerFile().Where(f => f.Rows.Any(r => r.Any(c => c is >= 'a' and <= 'i'))))
        {
            var closed = rows.Select(r => new string(r.Select(c => c is >= 'a' and <= 'i' ? '#' : c).ToArray())).ToArray();

            Assert.False(PuzzleSolver.Solve(PuzzleDefinition.Parse(closed)).IsSolvable, name);
        }
    }

    [Fact]
    public void A_puzzle_with_a_heavy_crate_cannot_be_solved_when_the_heavy_crate_is_a_wall()
    {
        foreach (var (name, rows) in RowsPerFile().Where(f => f.Rows.Any(r => r.Any(c => c is >= 'A' and <= 'I'))))
        {
            var fixedCrate = rows.Select(r => new string(r.Select(c => c is >= 'A' and <= 'I' ? '#' : c).ToArray())).ToArray();

            Assert.False(PuzzleSolver.Solve(PuzzleDefinition.Parse(fixedCrate)).IsSolvable, name);
        }
    }

    private static IEnumerable<(string Name, string[] Rows)> RowsPerFile() =>
        HomeRockPuzzles.Files.Select(f =>
        {
            using var doc = System.Text.Json.JsonDocument.Parse(f.Json);
            return (f.FileName, doc.RootElement.GetProperty("rows").EnumerateArray().Select(r => r.GetString()!).ToArray());
        });
}

internal enum Element
{
    Crate,
    Door,
    HeavyCrate,
    SecondRobot,
}

internal static class Elements
{
    public static HashSet<Element> Of(PuzzleDefinition def)
    {
        var set = new HashSet<Element>();
        if (def.StartCrates.Length > 0) set.Add(Element.Crate);
        if (def.Doors.Length > 0) set.Add(Element.Door);
        if (def.StartCrates.Any(c => c.IsHeavy)) set.Add(Element.HeavyCrate);
        if (def.Robots.Length >= 2) set.Add(Element.SecondRobot);
        return set;
    }
}

internal readonly record struct Usage(int Pushes, int HeavyPushes, int DoorSquaresWalked)
{
    public static Usage Of(PuzzleDefinition def)
    {
        var game = new PuzzleGame(def);
        int pushes = 0, heavy = 0, doors = 0;
        foreach (var move in PuzzleSolver.Solve(def).Moves)
        {
            var result = game.Move(move);
            if (result.Outcome == MoveOutcome.Pushed)
            {
                pushes++;
                if (game.State.CrateAt(game.State.Bolt.Step(move)) is { IsHeavy: true })
                {
                    heavy++;
                }
            }
            if (def.DoorChannelAt(game.State.Bolt) != 0)
            {
                doors++;
            }
        }
        return new Usage(pushes, heavy, doors);
    }
}
