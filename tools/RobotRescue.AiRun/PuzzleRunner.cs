using System.Text.Json;

namespace RobotRescue.AiRun;

/// <summary>One model playing one puzzle through the test interface.</summary>
internal static class PuzzleRunner
{
    public static async Task<AttemptResult> PlayAsync(
        IToolHost host,
        IModelFactory factory,
        IReadOnlyList<ToolSpec> tools,
        ModelSpec model,
        ListedPuzzle puzzle,
        string startReply,
        int maxToolCalls,
        CostMeter meter,
        CancellationToken cancellationToken)
    {
        var session = factory.Create(model, Prompts.System, tools);
        var allowed = tools.Select(t => t.Name).ToHashSet();
        var lastGrid = GridIn(startReply) ?? startReply;
        int moves = 0, hints = 0, calls = 0;
        long inputTokens = 0, outputTokens = 0;
        decimal cost = 0;
        var solved = false;
        string endReason;

        try
        {
            var turn = await session.StartAsync(Prompts.FirstMessage(puzzle.Number, puzzle.Name, startReply), cancellationToken);
            while (true)
            {
                inputTokens += turn.InputTokens;
                outputTokens += turn.OutputTokens;
                cost += model.Cost(turn.InputTokens, turn.OutputTokens);
                meter.Add(model, turn.InputTokens, turn.OutputTokens);

                if (turn.End != TurnEnd.ToolUse || turn.Calls.Count == 0)
                {
                    endReason = turn.End switch
                    {
                        TurnEnd.Refused => "the model refused",
                        TurnEnd.Truncated => "an answer was cut off at its token limit",
                        _ => "the model stopped without solving it",
                    };
                    break;
                }

                var results = new List<ToolResult>();
                foreach (var call in turn.Calls)
                {
                    if (solved || calls >= maxToolCalls)
                    {
                        results.Add(new ToolResult(call.Id, "Not run.", true));
                        continue;
                    }

                    calls++;
                    string text;
                    var isError = false;
                    if (!allowed.Contains(call.Name))
                    {
                        text = $"Error: there is no tool {call.Name}. Tools: {string.Join(", ", allowed.Order())}.";
                        isError = true;
                    }
                    else
                    {
                        text = await host.CallAsync(call.Name, call.Arguments, cancellationToken);
                        isError = text.StartsWith("Error", StringComparison.Ordinal);
                    }

                    if (!isError)
                    {
                        if (call.Name == "move")
                        {
                            moves++;
                        }
                        else if (call.Name == "get_hint")
                        {
                            hints++;
                        }
                    }
                    lastGrid = GridIn(text) ?? lastGrid;
                    solved |= text.Contains("Puzzle solved.", StringComparison.Ordinal);
                    results.Add(new ToolResult(call.Id, text, isError));
                }

                if (solved)
                {
                    endReason = "solved";
                    break;
                }
                if (calls >= maxToolCalls)
                {
                    endReason = $"stopped after {maxToolCalls} tool calls";
                    break;
                }

                turn = await session.ContinueAsync(results, cancellationToken);
            }
        }
        catch (BudgetExceededException)
        {
            endReason = "the cost cap was reached";
        }

        return new AttemptResult(model, solved, moves, hints, lastGrid, endReason, inputTokens, outputTokens, cost);
    }

    /// <summary>The grid part of a reply: from the line that starts with Grid to the end. Null when the reply has none.</summary>
    internal static string? GridIn(string reply)
    {
        if (reply.StartsWith("Grid ", StringComparison.Ordinal))
        {
            return reply.TrimEnd();
        }
        var index = reply.IndexOf("\nGrid ", StringComparison.Ordinal);
        return index < 0 ? null : reply[(index + 1)..].TrimEnd();
    }

    internal static IReadOnlyDictionary<string, JsonElement> NoArguments { get; } = new Dictionary<string, JsonElement>();
}
