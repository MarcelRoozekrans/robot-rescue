using RobotRescue.Core.Levels;
using RobotRescue.Core.Solver;

namespace RobotRescue.AiRun.Tests;

public class AiRunnerTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 18, 10, 30, 0, TimeSpan.Zero);
    private static readonly int PuzzleCount = HomeRockPuzzles.All.Count;

    private static RunOptions Options(decimal cost = 5m, int calls = 40) => new(true, cost, calls, "unused.md");

    private static async Task<(RunReport Report, SpyHost Host, List<string> Log)> Run(ScriptedModels models, RunOptions? options = null, Func<string, int, bool>? failOn = null)
    {
        await using var real = await McpToolHost.StartAsync(CancellationToken.None);
        var host = new SpyHost(real, failOn);
        var log = new List<string>();
        var report = await AiRunner.RunAsync(host, models, options ?? Options(), Start, log.Add, CancellationToken.None);
        return (report, host, log);
    }

    private static int Shortest(int number) => PuzzleSolver.Solve(HomeRockPuzzles.All[number - 1].Definition).Moves.Count;

    [Fact]
    public async Task Haiku_plays_every_puzzle_in_order_and_Sonnet_is_not_needed_when_it_solves_them_all()
    {
        var models = new ScriptedModels((_, _) => new SolverSession());

        var (report, host, _) = await Run(models);

        Assert.Equal(Enumerable.Range(1, PuzzleCount), report.Puzzles.Select(p => p.Number));
        Assert.All(report.Puzzles, p => Assert.Equal([Models.Haiku], p.Attempts.Select(a => a.Model)));
        Assert.All(report.Puzzles, p => Assert.True(p.Solved));
        Assert.DoesNotContain(report.Puzzles, p => p.IsProblem);
        Assert.Equal(Enumerable.Range(1, PuzzleCount), host.Calls.Where(c => c.Tool == "start_puzzle").Select((_, i) => i + 1));
        Assert.Null(report.StoppedEarly);
        Assert.Empty(report.NotPlayed);
    }

    [Fact]
    public async Task Every_puzzle_solved_leaves_the_station_with_all_five_rooms_open()
    {
        var (report, _, _) = await Run(new ScriptedModels((_, _) => new SolverSession()));

        Assert.Contains("Home Rock complete: yes.", report.Station);
        Assert.DoesNotContain("closed", report.Station);
        Assert.Equal(5, Enumerable.Range(1, 5).Count(i => report.Station.Contains($"{i}. ") && report.Station.Contains($"robot robot-{i}")));
    }

    [Fact]
    public async Task The_moves_of_an_attempt_are_the_moves_the_model_made()
    {
        var (report, _, _) = await Run(new ScriptedModels((_, _) => new SolverSession()));

        Assert.Equal(Enumerable.Range(1, PuzzleCount).Select(Shortest), report.Puzzles.Select(p => p.Attempts[0].Moves));
        Assert.All(report.Puzzles, p => Assert.Equal(0, p.Attempts[0].Hints));
    }

    [Fact]
    public async Task A_model_that_asks_for_many_moves_in_one_turn_is_played_the_same_way()
    {
        var (report, _, _) = await Run(new ScriptedModels((_, _) => new SolverSession(oneCallPerTurn: false)));

        Assert.All(report.Puzzles, p => Assert.True(p.Solved));
        Assert.Equal(Enumerable.Range(1, PuzzleCount).Select(Shortest), report.Puzzles.Select(p => p.Attempts[0].Moves));
    }

    [Fact]
    public async Task A_puzzle_Haiku_does_not_solve_is_replayed_once_by_Sonnet_and_both_results_are_kept()
    {
        var models = new ScriptedModels((model, _) => model == Models.Haiku ? new ScriptSession([("get_grid", null)]) : new SolverSession());

        var (report, host, _) = await Run(models);

        Assert.All(report.Puzzles, p => Assert.Equal([Models.Haiku, Models.Sonnet], p.Attempts.Select(a => a.Model)));
        Assert.All(report.Puzzles, p => Assert.False(p.Attempts[0].Solved));
        Assert.All(report.Puzzles, p => Assert.True(p.Attempts[1].Solved));
        Assert.Equal(PuzzleCount * 2, host.Calls.Count(c => c.Tool == "start_puzzle"));
    }

    [Fact]
    public async Task A_puzzle_that_Sonnet_solves_after_Haiku_failed_is_not_a_problem_by_itself()
    {
        var models = new ScriptedModels((model, _) => model == Models.Haiku ? new ScriptSession([("get_grid", null)]) : new SolverSession());

        var (report, _, _) = await Run(models);

        Assert.DoesNotContain(report.Puzzles, p => p.IsProblem);
    }

    [Fact]
    public async Task Sonnet_starts_from_a_fresh_puzzle_with_the_same_grid_Haiku_saw()
    {
        var sessions = new List<(ModelSpec Model, FakeSession Session)>();
        var models = new ScriptedModels((model, number) =>
        {
            FakeSession s = model == Models.Haiku && number == 1
                ? new ScriptSession([("move", "down")], [("move", "right")])
                : new SolverSession();
            sessions.Add((model, s));
            return s;
        });

        await Run(models, Options(calls: 2));

        var haiku = sessions.First(s => s.Model == Models.Haiku).Session.Messages[0];
        var sonnet = sessions.First(s => s.Model == Models.Sonnet).Session.Messages[0];
        Assert.Equal(haiku["Solve puzzle 1".Length..], sonnet["Solve puzzle 1".Length..]);
        Assert.Contains("Started puzzle 1 of", sonnet);
    }

    [Fact]
    public async Task A_puzzle_that_stays_unsolved_is_a_problem_and_the_report_shows_its_last_grid()
    {
        var (report, _, _) = await Run(new ScriptedModels((_, _) => new IdleSession()), Options(calls: 3));

        Assert.All(report.Puzzles, p => Assert.Equal(["stayed unsolved"], p.Problems));
        var text = ReportWriter.Render(report);
        Assert.Equal(PuzzleCount * 2, text.Split("```text").Length - 2);
        Assert.Contains("stopped after 3 tool calls", text);
        Assert.Contains("Home Rock complete: no.", report.Station);
    }

    [Fact]
    public async Task Three_hints_make_a_puzzle_a_problem_and_two_do_not()
    {
        var models = new ScriptedModels((_, number) => new SolverSession(hintsFirst: number switch { 2 => 3, 3 => 2, 5 => 7, _ => 0 }));

        var (report, _, _) = await Run(models);

        Assert.Equal([2, 5], report.Puzzles.Where(p => p.IsProblem).Select(p => p.Number));
        Assert.All(report.Puzzles, p => Assert.True(p.Solved));
        Assert.Equal(["needed 3 hints"], report.Puzzles[1].Problems);
        Assert.Empty(report.Puzzles[2].Problems);
    }

    [Fact]
    public async Task Hints_are_added_over_the_attempts_of_a_puzzle()
    {
        var models = new ScriptedModels((model, number) => number == 1
            ? model == Models.Haiku ? new ScriptSession([("get_hint", null)], [("get_hint", null)]) : new SolverSession(hintsFirst: 1)
            : new SolverSession());

        var (report, _, _) = await Run(models);

        var first = report.Puzzles[0];
        Assert.Equal(3, first.Hints);
        Assert.True(first.Solved);
        Assert.Equal(["needed 3 hints"], first.Problems);
        Assert.Equal([1], report.Puzzles.Where(p => p.IsProblem).Select(p => p.Number));
    }

    [Fact]
    public async Task A_puzzle_that_is_both_unsolved_and_hinted_names_both_reasons()
    {
        var (report, _, _) = await Run(new ScriptedModels((_, _) => new IdleSession(hints: 3)), Options(calls: 4));

        Assert.Equal(["stayed unsolved", "needed 6 hints"], report.Puzzles[0].Problems);
    }

    [Fact]
    public async Task A_model_that_stops_or_refuses_without_solving_is_reported_as_not_solved()
    {
        var (report, _, _) = await Run(new ScriptedModels((_, _) => new ScriptSession()));

        Assert.All(report.Puzzles, p => Assert.False(p.Solved));
        Assert.All(report.Puzzles.SelectMany(p => p.Attempts), a => Assert.Equal("the model stopped without solving it", a.EndReason));
    }

    [Fact]
    public async Task A_tool_the_player_was_not_given_is_answered_with_an_error_and_changes_nothing()
    {
        var sessions = new List<FakeSession>();
        var models = new ScriptedModels((_, _) =>
        {
            var s = new ScriptSession([("start_puzzle", null)], [("get_station", null)]);
            sessions.Add(s);
            return s;
        });

        var (_, host, _) = await Run(models, Options(calls: 5));

        var first = sessions[0].Received[0][0];
        Assert.True(first.IsError);
        Assert.StartsWith("Error: there is no tool start_puzzle", first.Text);
        Assert.Equal(PuzzleCount * 2, host.Calls.Count(c => c.Tool == "start_puzzle"));
        Assert.Equal(1, host.Calls.Count(c => c.Tool == "get_station"));
    }

    [Fact]
    public async Task The_player_only_gets_the_four_playing_tools()
    {
        var models = new ScriptedModels((_, _) => new SolverSession());

        await Run(models);

        Assert.All(models.Created, c => Assert.Equal(["get_grid", "get_hint", "move", "reset_puzzle"], c.Tools.Select(t => t.Name).Order().ToArray()));
        Assert.All(models.Created.SelectMany(c => c.Tools), t => Assert.False(string.IsNullOrWhiteSpace(t.Description)));
    }

    [Fact]
    public async Task Calls_after_the_puzzle_is_solved_in_the_same_turn_are_not_run()
    {
        var sessions = new List<FakeSession>();
        var models = new ScriptedModels((_, _) =>
        {
            var s = new SolverSession(oneCallPerTurn: false);
            sessions.Add(s);
            return s;
        });

        var (report, host, _) = await Run(models);

        Assert.All(report.Puzzles, p => Assert.True(p.Solved));
        Assert.Equal(PuzzleCount, host.Calls.Count(c => c.Tool == "start_puzzle"));
    }

    [Fact]
    public async Task The_run_stops_at_the_cost_cap_and_says_which_puzzles_were_not_played()
    {
        // A Haiku request of 1000 tokens in and 100 out costs $0.00015, so a cap of $0.001 is passed in the seventh request.
        var models = new ScriptedModels((_, _) => new IdleSession());

        var (report, _, _) = await Run(models, Options(cost: 0.001m, calls: 50));

        Assert.NotNull(report.StoppedEarly);
        Assert.Contains("cost cap", report.StoppedEarly);
        Assert.Single(report.Puzzles);
        Assert.Equal(Enumerable.Range(2, PuzzleCount - 1), report.NotPlayed);
        Assert.Equal("the cost cap was reached", report.Puzzles[0].Attempts[0].EndReason);
        Assert.Single(report.Puzzles[0].Attempts);
        Assert.True(report.Cost > 0.001m);
        Assert.True(report.Cost < 0.0012m);
    }

    [Fact]
    public async Task Puzzles_that_were_not_played_are_not_listed_as_problems()
    {
        var (report, _, _) = await Run(new ScriptedModels((_, _) => new IdleSession()), Options(cost: 0.001m, calls: 50));

        var text = ReportWriter.Render(report);

        Assert.Contains("The run did not finish.", text);
        Assert.Contains($"Not played: puzzle {string.Join(", ", Enumerable.Range(2, PuzzleCount - 1))}.", text);
        Assert.Equal(1, text.Split('\n').Count(l => l.StartsWith("- Puzzle ", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task The_cost_of_the_run_is_counted_from_the_tokens_of_every_request()
    {
        var (report, _, _) = await Run(new ScriptedModels((_, _) => new SolverSession()));

        // One request per move, each of 1000 tokens in and 100 out: $0.10 and $0.50 per million tokens.
        var requests = report.Puzzles.Sum(p => p.Attempts[0].Moves);
        Assert.Equal(requests * 0.00015m, report.Cost);
        Assert.Equal(report.Cost, report.Puzzles.SelectMany(p => p.Attempts).Sum(a => a.Cost));
    }

    [Fact]
    public async Task An_error_in_the_test_interface_ends_the_run_with_a_report_of_what_was_done()
    {
        var models = new ScriptedModels((_, _) => new SolverSession());

        var (report, _, _) = await Run(models, failOn: (tool, count) => tool == "start_puzzle" && count == 3);

        Assert.Equal(2, report.Puzzles.Count);
        Assert.Contains("while playing puzzle 3", report.StoppedEarly);
        Assert.Contains("went away", report.StoppedEarly);
        Assert.Equal(Enumerable.Range(3, PuzzleCount - 2), report.NotPlayed);
    }

    [Fact]
    public async Task Every_attempt_is_logged_while_the_run_goes()
    {
        var (_, _, log) = await Run(new ScriptedModels((_, _) => new SolverSession()));

        Assert.Equal(PuzzleCount, log.Count);
        Assert.StartsWith("Puzzle 1 first-walk, Claude Haiku 5.5: solved", log[0]);
    }
}
