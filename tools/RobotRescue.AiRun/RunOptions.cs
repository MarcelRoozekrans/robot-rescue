using System.Globalization;

namespace RobotRescue.AiRun;

internal sealed record RunOptions(bool Yes, decimal MaxCostUsd, int MaxToolCalls, string ReportPath)
{
    public const decimal DefaultMaxCostUsd = 5m;
    public const int DefaultMaxToolCalls = 80;

    public static string DefaultReportPath(DateTimeOffset now) =>
        Path.Combine("ai-run-reports", $"home-rock-{now.UtcDateTime:yyyyMMdd-HHmmss}.md");

    /// <summary>Reads the command line. Throws <see cref="ArgumentException"/> with a message for the person who typed it.</summary>
    public static RunOptions Parse(IReadOnlyList<string> args, DateTimeOffset now)
    {
        var yes = false;
        var maxCost = DefaultMaxCostUsd;
        var maxCalls = DefaultMaxToolCalls;
        var report = DefaultReportPath(now);

        for (var i = 0; i < args.Count; i++)
        {
            switch (args[i])
            {
                case "--yes":
                    yes = true;
                    break;
                case "--max-cost":
                    maxCost = decimal.TryParse(Value(args, ref i), NumberStyles.Number, CultureInfo.InvariantCulture, out var cost) && cost > 0
                        ? cost
                        : throw new ArgumentException("--max-cost needs a positive number of US dollars, for example 5 or 2.5.");
                    break;
                case "--max-tool-calls":
                    maxCalls = int.TryParse(Value(args, ref i), NumberStyles.None, CultureInfo.InvariantCulture, out var calls) && calls > 0
                        ? calls
                        : throw new ArgumentException("--max-tool-calls needs a whole number above 0.");
                    break;
                case "--report":
                    report = Value(args, ref i);
                    break;
                default:
                    throw new ArgumentException($"Unknown option {args[i]}. Options: --yes, --max-cost <usd>, --max-tool-calls <n>, --report <path>.");
            }
        }
        return new RunOptions(yes, maxCost, maxCalls, report);
    }

    private static string Value(IReadOnlyList<string> args, ref int i)
    {
        var option = args[i];
        return ++i < args.Count ? args[i] : throw new ArgumentException($"{option} needs a value.");
    }
}
