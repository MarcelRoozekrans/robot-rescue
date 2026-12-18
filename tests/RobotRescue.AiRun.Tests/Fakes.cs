using System.Text.Json;
using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Solver;

namespace RobotRescue.AiRun.Tests;

/// <summary>Makes the sessions of a run from a function of the model and the puzzle. No API, no cost.</summary>
internal sealed class ScriptedModels(Func<ModelSpec, int, IModelSession> make) : IModelFactory
{
    public List<(ModelSpec Model, IReadOnlyList<ToolSpec> Tools)> Created { get; } = [];

    public IModelSession Create(ModelSpec model, string system, IReadOnlyList<ToolSpec> tools)
    {
        Created.Add((model, tools));
        return new Lazy(model, make);
    }

    /// <summary>The puzzle number is only known from the first message, so the real session is made then.</summary>
    private sealed class Lazy(ModelSpec model, Func<ModelSpec, int, IModelSession> make) : IModelSession
    {
        private IModelSession? _inner;

        public Task<ModelTurn> StartAsync(string message, CancellationToken cancellationToken)
        {
            var number = int.Parse(message["Solve puzzle ".Length..].Split(',')[0]);
            _inner = make(model, number);
            return _inner.StartAsync(message, cancellationToken);
        }

        public Task<ModelTurn> ContinueAsync(IReadOnlyList<ToolResult> results, CancellationToken cancellationToken) =>
            _inner!.ContinueAsync(results, cancellationToken);
    }
}

internal abstract class FakeSession : IModelSession
{
    private int _next;

    public List<string> Messages { get; } = [];

    public List<IReadOnlyList<ToolResult>> Received { get; } = [];

    protected virtual long InputTokens => 1000;

    protected virtual long OutputTokens => 100;

    public Task<ModelTurn> StartAsync(string message, CancellationToken cancellationToken)
    {
        Messages.Add(message);
        Begin(message);
        return Task.FromResult(Turn());
    }

    public Task<ModelTurn> ContinueAsync(IReadOnlyList<ToolResult> results, CancellationToken cancellationToken)
    {
        Received.Add(results);
        return Task.FromResult(Turn());
    }

    protected virtual void Begin(string firstMessage)
    {
    }

    /// <summary>The calls of the next turn, or null when the model is finished.</summary>
    protected abstract IReadOnlyList<(string Tool, string? Argument)>? Next();

    private ModelTurn Turn()
    {
        var calls = Next();
        if (calls is null)
        {
            return new ModelTurn("Done.", [], TurnEnd.Finished, InputTokens, OutputTokens);
        }
        var list = calls.Select(c => new ToolCall($"call-{_next++}", c.Tool, Arguments(c))).ToList();
        return new ModelTurn("", list, TurnEnd.ToolUse, InputTokens, OutputTokens);
    }

    private static IReadOnlyDictionary<string, JsonElement> Arguments((string Tool, string? Argument) call) =>
        call.Argument is null
            ? new Dictionary<string, JsonElement>()
            : new Dictionary<string, JsonElement> { ["direction"] = JsonSerializer.SerializeToElement(call.Argument) };

    /// <summary>The rows of the grid in the first message.</summary>
    protected static string[] GridRows(string message)
    {
        var lines = message.Split('\n');
        var header = Array.FindIndex(lines, l => l.StartsWith("Grid ", StringComparison.Ordinal));
        var height = int.Parse(lines[header]["Grid ".Length..].Split(',')[0].Split('x')[1]);
        return lines.Skip(header + 1).Take(height).Select(l => l.TrimEnd('\r')).ToArray();
    }
}

/// <summary>Asks for some hints, then plays the shortest solution of the grid it was shown, one move a turn.</summary>
internal sealed class SolverSession(int hintsFirst = 0, bool oneCallPerTurn = true) : FakeSession
{
    private readonly Queue<(string, string?)> _calls = new();

    protected override void Begin(string firstMessage)
    {
        for (var i = 0; i < hintsFirst; i++)
        {
            _calls.Enqueue(("get_hint", null));
        }
        var definition = PuzzleDefinition.Parse(GridRows(firstMessage));
        foreach (var move in PuzzleSolver.Solve(definition).Moves)
        {
            _calls.Enqueue(("move", move.ToString().ToLowerInvariant()));
        }
    }

    protected override IReadOnlyList<(string Tool, string? Argument)>? Next()
    {
        if (_calls.Count == 0)
        {
            return null;
        }
        if (oneCallPerTurn)
        {
            return [_calls.Dequeue()];
        }
        var all = _calls.ToList();
        _calls.Clear();
        return all;
    }
}

/// <summary>Asks for some hints and then only looks at the grid, for ever. It never changes the puzzle.</summary>
internal sealed class IdleSession(int hints = 0) : FakeSession
{
    private int _turn;

    protected override IReadOnlyList<(string Tool, string? Argument)>? Next() =>
        [_turn++ < hints ? ("get_hint", null) : ("get_grid", null)];
}

/// <summary>Does what a script says, one turn each, and finishes when it is out.</summary>
internal sealed class ScriptSession(params (string Tool, string? Argument)[][] turns) : FakeSession
{
    private int _turn;

    protected override IReadOnlyList<(string Tool, string? Argument)>? Next() =>
        _turn < turns.Length ? turns[_turn++] : null;
}

/// <summary>Wraps the test interface to record the calls, or to fail on a call.</summary>
internal sealed class SpyHost(IToolHost inner, Func<string, int, bool>? failOn = null) : IToolHost
{
    private readonly Dictionary<string, int> _counts = [];

    public List<(string Tool, string Arguments)> Calls { get; } = [];

    public Task<IReadOnlyList<ToolSpec>> ListToolsAsync(CancellationToken cancellationToken) => inner.ListToolsAsync(cancellationToken);

    public Task<string> CallAsync(string tool, IReadOnlyDictionary<string, JsonElement> arguments, CancellationToken cancellationToken)
    {
        Calls.Add((tool, JsonSerializer.Serialize(arguments)));
        _counts[tool] = _counts.GetValueOrDefault(tool) + 1;
        if (failOn?.Invoke(tool, _counts[tool]) == true)
        {
            throw new IOException("the test interface went away");
        }
        return inner.CallAsync(tool, arguments, cancellationToken);
    }
}
