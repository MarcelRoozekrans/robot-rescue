namespace RobotRescue.AiRun;

internal sealed record AttemptResult(
    ModelSpec Model,
    bool Solved,
    int Moves,
    int Hints,
    string LastGrid,
    string EndReason,
    long InputTokens,
    long OutputTokens,
    decimal Cost);

/// <summary>Everything that was tried on one puzzle: Haiku first and, when Haiku did not solve it, Sonnet.</summary>
internal sealed record PuzzleOutcome(int Number, string Name, IReadOnlyList<AttemptResult> Attempts)
{
    /// <summary>A puzzle that needs this many hints, counted over all attempts, is a problem.</summary>
    public const int HintsThatMakeAProblem = 3;

    public bool Solved => Attempts.Any(a => a.Solved);

    public int Hints => Attempts.Sum(a => a.Hints);

    /// <summary>The reasons this puzzle is a problem. Empty when it is not one.</summary>
    public IReadOnlyList<string> Problems
    {
        get
        {
            var problems = new List<string>();
            if (!Solved)
            {
                problems.Add("stayed unsolved");
            }
            if (Hints >= HintsThatMakeAProblem)
            {
                problems.Add($"needed {Hints} hints");
            }
            return problems;
        }
    }

    public bool IsProblem => Problems.Count > 0;
}

internal sealed record RunReport(
    DateTimeOffset StartedAt,
    IReadOnlyList<PuzzleOutcome> Puzzles,
    IReadOnlyList<int> NotPlayed,
    string Station,
    decimal Cost,
    decimal CostCap,
    string? StoppedEarly);
