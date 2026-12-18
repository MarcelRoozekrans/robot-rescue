using System.Diagnostics;

namespace RobotRescue.AiRun.Tests;

/// <summary>Runs the real command line tool as a process. None of these runs reach the API: each one stops before the first request.</summary>
public class CommandTests
{
    private static readonly string Dll = Path.Combine(AppContext.BaseDirectory, "RobotRescue.AiRun.dll");

    private static async Task<(int Code, string Out, string Error)> RunAsync(string? apiKey, string input, params string[] args)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = Path.GetTempPath(),
        };
        start.ArgumentList.Add(Dll);
        foreach (var arg in args)
        {
            start.ArgumentList.Add(arg);
        }
        start.Environment.Remove("ANTHROPIC_API_KEY");
        if (apiKey is not null)
        {
            start.Environment["ANTHROPIC_API_KEY"] = apiKey;
        }
        // A tool that would otherwise reach a real server cannot do it from here.
        start.Environment["ANTHROPIC_BASE_URL"] = "http://127.0.0.1:1/";

        using var process = Process.Start(start)!;
        await process.StandardInput.WriteAsync(input);
        process.StandardInput.Close();
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        await process.WaitForExitAsync(timeout.Token);
        return (process.ExitCode, await output, await error);
    }

    [Fact]
    public async Task Without_an_API_key_nothing_starts_and_the_message_names_the_variable()
    {
        var (code, output, error) = await RunAsync(null, "", "--yes");

        Assert.Equal(2, code);
        Assert.Contains("ANTHROPIC_API_KEY is not set", error);
        Assert.DoesNotContain("costs money", output);
    }

    [Fact]
    public async Task The_cost_is_announced_before_anything_starts_and_a_missing_yes_stops_the_run()
    {
        var (code, output, _) = await RunAsync("test-key", "no\n");

        Assert.Equal(1, code);
        Assert.Contains("costs money", output);
        Assert.Contains("Claude Haiku 5.5", output);
        Assert.Contains("Claude Sonnet 5.5", output);
        Assert.Contains("$5", output);
        Assert.Contains("Type yes to start", output);
        Assert.Contains("Not started.", output);
        Assert.DoesNotContain("Puzzle 1", output);
    }

    [Fact]
    public async Task With_no_input_at_all_the_run_does_not_start()
    {
        var (code, output, _) = await RunAsync("test-key", "");

        Assert.Equal(1, code);
        Assert.Contains("Not started.", output);
    }

    [Fact]
    public async Task A_wrong_option_is_refused_before_the_cost_question()
    {
        var (code, output, error) = await RunAsync("test-key", "", "--max-cost", "free");

        Assert.Equal(2, code);
        Assert.Contains("--max-cost needs a positive number", error);
        Assert.DoesNotContain("costs money", output);
    }

    [Fact]
    public async Task The_cost_cap_from_the_command_line_is_in_the_notice()
    {
        var (_, output, _) = await RunAsync("test-key", "no\n", "--max-cost", "1.5");

        Assert.Contains("$1.5", output);
    }
}
