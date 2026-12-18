namespace RobotRescue.AiRun;

internal static class Models
{
    /// <summary>Plays every puzzle. Prices are those of a prompt up to 100 thousand tokens, and past that the long prices.</summary>
    public static readonly ModelSpec Haiku = new("claude-haiku-5-5", "Claude Haiku 5.5", "medium", 0.10m, 0.50m, 100_000, 0.50m, 2.50m);

    /// <summary>Replays a puzzle that Haiku did not solve, so a hard puzzle can be told apart from a weak model.</summary>
    public static readonly ModelSpec Sonnet = new("claude-sonnet-5-5", "Claude Sonnet 5.5", "high", 2.00m, 10.00m);
}

internal sealed class BudgetExceededException(decimal cap) : Exception($"The cost cap of ${cap:0.00} is reached.");

/// <summary>Adds up what the run spends, by the token counts the API reports, and stops it at the cap.</summary>
internal sealed class CostMeter(decimal cap)
{
    public decimal Cap { get; } = cap;

    public decimal Total { get; private set; }

    public bool Exceeded => Total > Cap;

    /// <summary>Adds one request. Throws when that takes the total past the cap, so the run overshoots by at most one request.</summary>
    public decimal Add(ModelSpec model, long inputTokens, long outputTokens)
    {
        var cost = model.Cost(inputTokens, outputTokens);
        Total += cost;
        if (Exceeded)
        {
            throw new BudgetExceededException(Cap);
        }
        return cost;
    }
}
