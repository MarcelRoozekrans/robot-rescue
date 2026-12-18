using System.Text.Json;

namespace RobotRescue.AiRun;

/// <summary>
/// The whole run. Haiku plays every puzzle in order. A puzzle it does not solve is started again and
/// replayed once by Sonnet. The run starts every puzzle itself, so the order holds whatever the models do.
/// </summary>
internal static class AiRunner
{
    public static async Task<RunReport> RunAsync(
        IToolHost host,
        IModelFactory factory,
        RunOptions options,
        DateTimeOffset startedAt,
        Action<string> log,
        CancellationToken cancellationToken)
    {
        var meter = new CostMeter(options.MaxCostUsd);
        var outcomes = new List<PuzzleOutcome>();
        var notPlayed = new List<int>();
        string? stoppedEarly = null;

        var tools = (await host.ListToolsAsync(cancellationToken)).Where(t => Prompts.PlayerTools.Contains(t.Name)).ToList();
        var puzzles = PuzzleList.Parse(await host.CallAsync("list_puzzles", PuzzleRunner.NoArguments, cancellationToken));
        if (puzzles.Count == 0)
        {
            throw new InvalidOperationException("The test interface lists no puzzles.");
        }

        var current = 0;
        try
        {
            foreach (var puzzle in puzzles)
            {
                current = puzzle.Number;
                if (stoppedEarly is not null)
                {
                    notPlayed.Add(puzzle.Number);
                    continue;
                }

                var attempts = new List<AttemptResult>();
                foreach (var model in new[] { Models.Haiku, Models.Sonnet })
                {
                    var start = await host.CallAsync("start_puzzle", Number(puzzle.Number), cancellationToken);
                    var attempt = await PuzzleRunner.PlayAsync(host, factory, tools, model, puzzle, start, options.MaxToolCalls, meter, cancellationToken);
                    attempts.Add(attempt);
                    log($"Puzzle {puzzle.Number} {puzzle.Name}, {model.Label}: {(attempt.Solved ? "solved" : "not solved")}, {attempt.Moves} moves, {attempt.Hints} hints, {attempt.EndReason}. Cost so far ${meter.Total:0.0000}.");

                    if (attempt.Solved || meter.Exceeded)
                    {
                        break;
                    }
                }
                outcomes.Add(new PuzzleOutcome(puzzle.Number, puzzle.Name, attempts));

                if (meter.Exceeded)
                {
                    stoppedEarly = $"The cost cap of ${meter.Cap:0.00} was reached while playing puzzle {puzzle.Number}.";
                }
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            stoppedEarly = $"The run stopped by an error while playing puzzle {current}: {ex.GetType().Name}: {ex.Message}";
            notPlayed.AddRange(puzzles.Where(p => p.Number >= current).Select(p => p.Number));
        }

        string station;
        try
        {
            station = await host.CallAsync("get_station", PuzzleRunner.NoArguments, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            station = $"Error: the station could not be read: {ex.Message}";
        }

        return new RunReport(startedAt, outcomes, notPlayed, station, meter.Total, meter.Cap, stoppedEarly);
    }

    private static IReadOnlyDictionary<string, JsonElement> Number(int number) =>
        new Dictionary<string, JsonElement> { ["number"] = JsonSerializer.SerializeToElement(number) };
}
