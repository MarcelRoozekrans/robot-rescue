using System.Text.Json;

namespace RobotRescue.AiRun;

/// <summary>A model that plays, with the price the cost cap is counted in. Prices are US dollars per million tokens.</summary>
internal sealed record ModelSpec(
    string Id,
    string Label,
    string Effort,
    decimal InputPerMillion,
    decimal OutputPerMillion,
    int LongPromptTokens = 0,
    decimal LongInputPerMillion = 0,
    decimal LongOutputPerMillion = 0)
{
    /// <summary>The cost of one request. A prompt past <see cref="LongPromptTokens"/> is priced at the long rates.</summary>
    public decimal Cost(long inputTokens, long outputTokens)
    {
        var long_ = LongPromptTokens > 0 && inputTokens > LongPromptTokens;
        var input = long_ ? LongInputPerMillion : InputPerMillion;
        var output = long_ ? LongOutputPerMillion : OutputPerMillion;
        return (inputTokens * input + outputTokens * output) / 1_000_000m;
    }
}

/// <summary>A tool the player may use, as the test interface describes it.</summary>
internal sealed record ToolSpec(string Name, string Description, JsonElement Schema);

internal sealed record ToolCall(string Id, string Name, IReadOnlyDictionary<string, JsonElement> Arguments);

internal sealed record ToolResult(string CallId, string Text, bool IsError);

internal enum TurnEnd
{
    /// <summary>The model asked for tools and wants the results.</summary>
    ToolUse,
    /// <summary>The model finished its answer.</summary>
    Finished,
    /// <summary>The model declined the request.</summary>
    Refused,
    /// <summary>The answer hit its token limit.</summary>
    Truncated,
}

internal sealed record ModelTurn(string Text, IReadOnlyList<ToolCall> Calls, TurnEnd End, long InputTokens, long OutputTokens);

/// <summary>One conversation with a model. It keeps its own history.</summary>
internal interface IModelSession
{
    Task<ModelTurn> StartAsync(string message, CancellationToken cancellationToken);

    Task<ModelTurn> ContinueAsync(IReadOnlyList<ToolResult> results, CancellationToken cancellationToken);
}

internal interface IModelFactory
{
    IModelSession Create(ModelSpec model, string system, IReadOnlyList<ToolSpec> tools);
}

/// <summary>The test interface, as the run sees it.</summary>
internal interface IToolHost
{
    Task<IReadOnlyList<ToolSpec>> ListToolsAsync(CancellationToken cancellationToken);

    /// <summary>Calls a tool. A failed call comes back as text that starts with Error.</summary>
    Task<string> CallAsync(string tool, IReadOnlyDictionary<string, JsonElement> arguments, CancellationToken cancellationToken);
}
