using System.Globalization;
using Anthropic;
using RobotRescue.AiRun;

// Numbers and dates print the same on every machine, in the console and in the report.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var started = DateTimeOffset.UtcNow;

RunOptions options;
try
{
    options = RunOptions.Parse(args, started);
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine(ex.Message);
    return 2;
}

var key = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");
if (string.IsNullOrWhiteSpace(key))
{
    Console.Error.WriteLine("ANTHROPIC_API_KEY is not set. Set it in your shell for this run; the tool never stores it.");
    return 2;
}

Console.WriteLine($"""
    This starts a real AI run and it costs money.

    {Models.Haiku.Label} plays all Home Rock puzzles in order through the test interface. A puzzle it does not solve is replayed once by {Models.Sonnet.Label}.
    Prices per million tokens, input and output: {Models.Haiku.Label} ${Models.Haiku.InputPerMillion}/${Models.Haiku.OutputPerMillion}, {Models.Sonnet.Label} ${Models.Sonnet.InputPerMillion}/${Models.Sonnet.OutputPerMillion}.
    The run stops by itself when its own count reaches ${options.MaxCostUsd} (change it with --max-cost). It makes at most {options.MaxToolCalls} tool calls per puzzle and model.
    The report is written to {options.ReportPath}.
    """);

if (!options.Yes)
{
    Console.Write("Type yes to start: ");
    if (!string.Equals(Console.ReadLine()?.Trim(), "yes", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Not started.");
        return 1;
    }
}

using var cancel = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cancel.Cancel();
};

await using var host = await McpToolHost.StartAsync(cancel.Token);
AnthropicClient client = new() { ApiKey = key };
var report = await AiRunner.RunAsync(host, new AnthropicModels(client), options, started, Console.WriteLine, cancel.Token);

var directory = Path.GetDirectoryName(Path.GetFullPath(options.ReportPath));
if (!string.IsNullOrEmpty(directory))
{
    Directory.CreateDirectory(directory);
}
await File.WriteAllTextAsync(options.ReportPath, ReportWriter.Render(report), cancel.Token);

var problems = report.Puzzles.Count(p => p.IsProblem);
Console.WriteLine($"Done. {report.Puzzles.Count(p => p.Solved)} of {report.Puzzles.Count} puzzles solved, {problems} flagged as a problem, about ${report.Cost:0.0000} by the run's own count. Report: {options.ReportPath}");
return report.StoppedEarly is null ? 0 : 3;
