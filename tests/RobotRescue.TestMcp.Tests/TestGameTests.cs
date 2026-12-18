using RobotRescue.Core.Levels;
using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Solver;
using RobotRescue.TestMcp;

namespace RobotRescue.TestMcp.Tests;

public class TestGameTests
{
    private static readonly IReadOnlyList<NamedPuzzle> Puzzles = HomeRockPuzzles.All;

    private static string Word(Direction d) => d.ToString().ToLowerInvariant();

    private static void Solve(TestGame game, int number)
    {
        game.StartPuzzle(number);
        foreach (var move in PuzzleSolver.Solve(Puzzles[number - 1].Definition).Moves)
        {
            game.Move(Word(move));
        }
    }

    [Fact]
    public void Every_tool_that_needs_a_puzzle_says_so_before_one_is_started()
    {
        var game = new TestGame();

        Assert.StartsWith("Error: no puzzle is started", game.GetGrid());
        Assert.StartsWith("Error: no puzzle is started", game.Move("up"));
        Assert.StartsWith("Error: no puzzle is started", game.Hint());
        Assert.StartsWith("Error: no puzzle is started", game.Reset());
    }

    [Fact]
    public void The_puzzle_list_has_one_line_per_puzzle_with_its_robot()
    {
        var lines = new TestGame().ListPuzzles().Split('\n');

        Assert.Equal(Puzzles.Count, lines.Length);
        Assert.Contains("1. first-walk: 3x3, robot robot-1 (not rescued)", lines[0]);
        Assert.Contains("rescues its robot when solved", lines[1]);
        Assert.DoesNotContain("rescues its robot", lines[0]);
    }

    [Fact]
    public void Starting_without_a_number_starts_the_first_puzzle_of_the_next_robot()
    {
        var game = new TestGame();

        Assert.StartsWith("Started puzzle 1 of 10: first-walk", game.StartPuzzle());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    [InlineData(-3)]
    public void A_puzzle_number_outside_the_list_is_an_error_and_keeps_the_current_puzzle(int number)
    {
        var game = new TestGame();
        game.StartPuzzle(2);

        var answer = game.StartPuzzle(number);

        Assert.StartsWith($"Error: there is no puzzle {number}", answer);
        Assert.Same(Puzzles[1].Definition, game.Game!.Definition);
    }

    [Fact]
    public void An_unknown_direction_is_an_error_and_changes_nothing()
    {
        var game = new TestGame();
        game.StartPuzzle(1);
        var before = game.GetGrid();

        Assert.StartsWith("Error: \"sideways\" is not a direction", game.Move("sideways"));
        Assert.Equal(before, game.GetGrid());
    }

    [Fact]
    public void A_direction_is_not_case_sensitive()
    {
        var game = new TestGame();
        game.StartPuzzle(1);

        Assert.StartsWith("Moved down: Bolt walked one square.", game.Move("  DOWN "));
    }

    [Fact]
    public void A_blocked_move_says_so_and_changes_nothing()
    {
        var game = new TestGame();
        game.StartPuzzle(1);
        var before = game.GetGrid();

        var answer = game.Move("up");

        Assert.StartsWith("Moved up: blocked, nothing changed.", answer);
        Assert.Equal(before, game.GetGrid());
    }

    [Fact]
    public void Moves_through_the_tools_end_in_the_same_state_and_grid_as_the_core_rules_alone()
    {
        for (var number = 1; number <= Puzzles.Count; number++)
        {
            var definition = Puzzles[number - 1].Definition;
            var moves = PuzzleSolver.Solve(definition).Moves;

            var game = new TestGame();
            game.StartPuzzle(number);
            var direct = new PuzzleGame(definition);
            foreach (var move in moves)
            {
                game.Move(Word(move));
                direct.Move(move);

                Assert.Equal(direct.State, game.Game!.State);
            }

            Assert.True(direct.IsSolved, $"puzzle {number} should be solved by the core");
            Assert.Equal(GridText.Render(definition, direct.State), game.GetGrid());
        }
    }

    [Fact]
    public void Blocked_and_wandering_moves_also_match_the_core()
    {
        var definition = Puzzles[4].Definition;
        var game = new TestGame();
        game.StartPuzzle(5);
        var direct = new PuzzleGame(definition);
        var rng = new Random(12345);
        Direction[] all = [Direction.Up, Direction.Down, Direction.Left, Direction.Right];

        for (var i = 0; i < 200 && !direct.IsSolved; i++)
        {
            var move = all[rng.Next(all.Length)];
            game.Move(Word(move));
            direct.Move(move);

            Assert.Equal(direct.State, game.Game!.State);
        }
        Assert.Equal(GridText.Render(definition, direct.State), game.GetGrid());
    }

    [Fact]
    public void Every_reply_ends_its_lines_with_a_line_feed_on_every_platform()
    {
        var game = new TestGame();
        var replies = new List<string> { game.ListPuzzles(), game.GetStation(), game.StartPuzzle(4), game.GetGrid(), game.Move("left"), game.Hint(), game.Reset() };

        Assert.All(replies, r => Assert.DoesNotContain('\r', r));
    }

        [Fact]
    public void Reset_puts_the_puzzle_back_at_its_start()
    {
        var game = new TestGame();
        var start = game.StartPuzzle(3);
        game.Move("right");
        game.Move("down");

        var answer = game.Reset();

        Assert.Equal(Puzzles[2].Definition.StartState, game.Game!.State);
        Assert.EndsWith(start[(start.IndexOf('\n') + 1)..], answer);
    }

    [Fact]
    public void The_hint_is_the_first_move_of_the_cores_shortest_solution_and_changes_nothing()
    {
        for (var number = 1; number <= Puzzles.Count; number++)
        {
            var game = new TestGame();
            game.StartPuzzle(number);
            var before = game.GetGrid();
            var first = PuzzleSolver.Solve(Puzzles[number - 1].Definition).Moves[0];

            Assert.Equal($"Hint: move {Word(first)}.", game.Hint());
            Assert.Equal(before, game.GetGrid());
        }
    }

    [Fact]
    public void A_puzzle_that_is_not_the_last_of_its_robot_does_not_rescue_it()
    {
        var game = new TestGame();

        Solve(game, 1);

        Assert.Contains("Home Rock complete: no.", game.GetStation());
        Assert.Contains("1. landing-pad: closed", game.GetStation());
    }

    [Fact]
    public void Solving_the_last_puzzle_of_a_robot_opens_the_next_room_with_that_robot()
    {
        var game = new TestGame();
        Solve(game, 1);
        game.StartPuzzle(2);
        string last = "";
        foreach (var move in PuzzleSolver.Solve(Puzzles[1].Definition).Moves)
        {
            last = game.Move(Word(move));
        }

        Assert.Contains("Robot robot-1 is rescued and room landing-pad opened.", last);
        Assert.Contains("1. landing-pad: open, robot robot-1", game.GetStation());
        Assert.Contains("Rescued robots: robot-1.", game.GetStation());
    }

    [Fact]
    public void A_solved_puzzle_that_has_a_next_one_for_the_same_robot_points_to_it()
    {
        var game = new TestGame();
        game.StartPuzzle(1);
        var moves = PuzzleSolver.Solve(Puzzles[0].Definition).Moves;
        string last = "";
        foreach (var move in moves)
        {
            last = game.Move(Word(move));
        }

        Assert.Contains("Puzzle solved. Puzzle 2 is the next one for robot robot-1; use start_puzzle.", last);
    }

    [Fact]
    public void Moving_in_a_solved_puzzle_is_an_error()
    {
        var game = new TestGame();
        Solve(game, 1);

        Assert.StartsWith("Error: this puzzle is solved", game.Move("up"));
    }

    [Fact]
    public void Starting_without_a_number_after_a_solved_puzzle_goes_on_to_the_next_one_of_the_same_robot()
    {
        var game = new TestGame();
        Solve(game, 1);

        Assert.StartsWith("Started puzzle 2 of 10: first-rescue", game.StartPuzzle());
    }

    [Fact]
    public void Playing_every_puzzle_in_order_with_the_default_start_rescues_all_five_robots()
    {
        var game = new TestGame();
        string answer;
        var guard = 0;
        while (!(answer = game.StartPuzzle()).StartsWith("Error", StringComparison.Ordinal) && guard++ < 20)
        {
            var started = int.Parse(answer.Split(' ')[2]);
            foreach (var move in PuzzleSolver.Solve(Puzzles[started - 1].Definition).Moves)
            {
                game.Move(Word(move));
            }
        }

        var station = game.GetStation();
        Assert.Contains("Home Rock complete: yes.", station);
        Assert.Contains("5. repair-bay: open, robot robot-5", station);
        Assert.StartsWith("Error: every robot is rescued", answer);
    }

    [Fact]
    public void The_last_rescue_says_home_rock_is_complete()
    {
        var game = new TestGame();
        string last = "";
        foreach (var number in Enumerable.Range(1, Puzzles.Count))
        {
            game.StartPuzzle(number);
            foreach (var move in PuzzleSolver.Solve(Puzzles[number - 1].Definition).Moves)
            {
                last = game.Move(Word(move));
            }
        }

        Assert.Contains("All five robots are rescued: Home Rock is complete.", last);
    }

    [Fact]
    public void A_wedged_puzzle_is_reported_in_the_move_and_in_the_hint()
    {
        // The stuck robot blocks the crate, so no move can ever solve this puzzle.
        var game = new TestGame([new NamedPuzzle("wedged", PuzzleDefinition.Parse(["@$R"]), "robot-x")]);
        game.StartPuzzle(1);

        Assert.Contains("No move leads to a solution from here. Use reset_puzzle.", game.Move("right"));
        Assert.Equal("No move leads to a solution from here. Use reset_puzzle.", game.Hint());
    }

    [Fact]
    public void Two_sessions_do_not_share_progress()
    {
        var first = new TestGame();
        var second = new TestGame();
        Solve(first, 1);
        first.StartPuzzle(2);
        foreach (var move in PuzzleSolver.Solve(Puzzles[1].Definition).Moves)
        {
            first.Move(Word(move));
        }

        Assert.Contains("Rescued robots: none.", second.GetStation());
    }

    [Fact]
    public void Reaching_the_gate_solves_the_first_puzzle_of_a_pair_without_a_rescue()
    {
        var game = new TestGame();
        game.StartPuzzle(1);
        string last = "";
        foreach (var move in PuzzleSolver.Solve(Puzzles[0].Definition).Moves)
        {
            last = game.Move(Word(move));
        }

        Assert.Contains("Bolt reached the gate.", last);
        Assert.Contains("Puzzle solved. Puzzle 2 is the next one for robot robot-1", last);
        Assert.Contains("Rescued robots: none.", game.GetStation());
    }
}
