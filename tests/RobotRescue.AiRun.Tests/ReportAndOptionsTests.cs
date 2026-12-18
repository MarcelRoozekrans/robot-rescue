namespace RobotRescue.AiRun.Tests;

public class ReportAndOptionsTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 18, 10, 30, 0, TimeSpan.Zero);

    private static AttemptResult Attempt(ModelSpec model, bool solved, int moves, int hints, string grid = "Grid 2x1:\n@R", string end = "solved") =>
        new(model, solved, moves, hints, grid, end, 1000, 100, 0.01m);

    private static RunReport Report(params PuzzleOutcome[] puzzles) =>
        new(Start, puzzles, [], "Station: ok", 0.0123m, 5m, null);

    [Fact]
    public void The_report_lists_as_problems_exactly_the_unsolved_and_the_three_hint_puzzles()
    {
        var report = Report(
            new PuzzleOutcome(1, "a", [Attempt(Models.Haiku, true, 3, 0)]),
            new PuzzleOutcome(2, "b", [Attempt(Models.Haiku, true, 5, 2)]),
            new PuzzleOutcome(3, "c", [Attempt(Models.Haiku, true, 5, 3)]),
            new PuzzleOutcome(4, "d", [Attempt(Models.Haiku, false, 5, 0, end: "stopped"), Attempt(Models.Sonnet, false, 6, 1, end: "stopped")]),
            new PuzzleOutcome(5, "e", [Attempt(Models.Haiku, false, 5, 0, end: "stopped"), Attempt(Models.Sonnet, true, 9, 0)]));

        var text = ReportWriter.Render(report);

        var problems = text.Split('\n').Where(l => l.StartsWith("- Puzzle ", StringComparison.Ordinal)).ToArray();
        Assert.Equal(["- Puzzle 3, c: needed 3 hints.", "- Puzzle 4, d: stayed unsolved."], problems);
    }

    [Fact]
    public void The_report_has_a_row_per_attempt_with_solved_moves_and_hints()
    {
        var report = Report(
            new PuzzleOutcome(5, "e", [Attempt(Models.Haiku, false, 5, 1, end: "stopped"), Attempt(Models.Sonnet, true, 9, 2)]));

        var text = ReportWriter.Render(report);

        Assert.Contains("| 5 | e | Claude Haiku 5.5 | no | 5 | 1 | stopped |", text);
        Assert.Contains("| 5 | e | Claude Sonnet 5.5 | yes | 9 | 2 | solved |", text);
    }

    [Fact]
    public void The_last_grid_is_shown_for_each_attempt_that_did_not_solve_and_not_for_the_others()
    {
        var report = Report(
            new PuzzleOutcome(1, "a", [Attempt(Models.Haiku, false, 1, 0, grid: "Grid 3x1:\n@.R", end: "stopped"), Attempt(Models.Sonnet, true, 2, 0, grid: "Grid 3x1:\n..@")]));

        var text = ReportWriter.Render(report);

        Assert.Contains("### Puzzle 1, a, Claude Haiku 5.5", text);
        Assert.Contains("@.R", text);
        Assert.DoesNotContain("### Puzzle 1, a, Claude Sonnet 5.5", text);
        Assert.DoesNotContain("..@", text);
    }

    [Fact]
    public void A_report_without_problems_says_so()
    {
        var text = ReportWriter.Render(Report(new PuzzleOutcome(1, "a", [Attempt(Models.Haiku, true, 3, 0)])));

        Assert.Contains("None among the puzzles played", text);
        Assert.DoesNotContain("## Last grid", text);
    }

    [Fact]
    public void The_report_names_the_models_the_date_the_cost_and_the_station()
    {
        var text = ReportWriter.Render(Report());

        Assert.Contains("Started 2026-12-18 10:30 UTC", text);
        Assert.Contains("claude-haiku-5-5", text);
        Assert.Contains("claude-sonnet-5-5", text);
        Assert.Contains("about $0.0123 against a cap of $5.00", text);
        Assert.Contains("Station: ok", text);
    }

    [Fact]
    public void The_report_looks_the_same_in_every_culture()
    {
        var before = Thread.CurrentThread.CurrentCulture;
        try
        {
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("nl-NL");
            Assert.Contains("about $0.0123 against a cap of $5.00", ReportWriter.Render(Report()));
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = before;
        }
    }

    [Fact]
    public void Options_have_safe_defaults_and_a_report_path_that_carries_the_time()
    {
        var options = RunOptions.Parse([], Start);

        Assert.False(options.Yes);
        Assert.Equal(5m, options.MaxCostUsd);
        Assert.Equal(80, options.MaxToolCalls);
        Assert.Equal(Path.Combine("ai-run-reports", "home-rock-20261218-103000.md"), options.ReportPath);
    }

    [Fact]
    public void Options_read_every_flag()
    {
        var options = RunOptions.Parse(["--yes", "--max-cost", "2.5", "--max-tool-calls", "30", "--report", "out.md"], Start);

        Assert.Equal(new RunOptions(true, 2.5m, 30, "out.md"), options);
    }

    [Theory]
    [InlineData("--max-cost")]
    [InlineData("--max-cost", "0")]
    [InlineData("--max-cost", "free")]
    [InlineData("--max-tool-calls", "-3")]
    [InlineData("--max-tool-calls", "many")]
    [InlineData("--report")]
    [InlineData("--go")]
    public void Wrong_options_are_refused_with_a_message(params string[] args)
    {
        var ex = Assert.Throws<ArgumentException>(() => RunOptions.Parse(args, Start));

        Assert.False(string.IsNullOrWhiteSpace(ex.Message));
    }

    [Fact]
    public void A_request_is_priced_by_its_model_and_a_long_Haiku_prompt_at_the_long_price()
    {
        Assert.Equal(0.51m, Models.Haiku.Cost(100_000, 1_000_000));   // $0.01 in, $0.50 out: not a long prompt
        Assert.Equal(0.10m, Models.Haiku.Cost(200_000, 0));            // a long prompt: $0.50 per million
        Assert.Equal(3.00m, Models.Haiku.Cost(1_000_000, 1_000_000)); // $0.50 in, $2.50 out
        Assert.Equal(12m, Models.Sonnet.Cost(1_000_000, 1_000_000));
    }

    [Fact]
    public void The_cost_meter_throws_when_a_request_passes_the_cap_and_keeps_the_total()
    {
        var meter = new CostMeter(1m);
        meter.Add(Models.Sonnet, 40_000, 0);

        Assert.False(meter.Exceeded);
        Assert.Throws<BudgetExceededException>(() => meter.Add(Models.Sonnet, 1_000_000, 0));
        Assert.True(meter.Exceeded);
        Assert.Equal(2.08m, meter.Total);
    }

    [Fact]
    public void The_puzzle_list_is_read_from_the_lines_of_list_puzzles()
    {
        var puzzles = PuzzleList.Parse("1. first-steps: 3x3, robot robot-1 (not rescued)\r\n2. first-push: 4x4, robot robot-1 (not rescued), rescues its robot when solved\nsomething else");

        Assert.Equal([new ListedPuzzle(1, "first-steps"), new ListedPuzzle(2, "first-push")], puzzles);
    }

    [Fact]
    public void The_grid_of_a_reply_is_found_at_the_start_or_after_the_first_line()
    {
        Assert.Equal("Grid 1x1:\n@", PuzzleRunner.GridIn("Grid 1x1:\n@\n"));
        Assert.Equal("Grid 1x1:\n@", PuzzleRunner.GridIn("Moved up.\nGrid 1x1:\n@"));
        Assert.Null(PuzzleRunner.GridIn("Hint: move up."));
    }
}
