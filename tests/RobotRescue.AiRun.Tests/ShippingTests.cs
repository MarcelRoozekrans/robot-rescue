namespace RobotRescue.AiRun.Tests;

/// <summary>The AI run costs money, so it never runs in CI. It is for testers and never ships to the phone. No key is ever committed.</summary>
public class ShippingTests
{
    private static string Root()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "RobotRescue.sln")))
        {
            dir = dir.Parent;
        }
        return dir?.FullName ?? throw new InvalidOperationException("RobotRescue.sln not found above the test folder.");
    }

    [Fact]
    public void The_workflows_never_start_the_AI_run()
    {
        var workflows = Directory.GetFiles(Path.Combine(Root(), ".github"), "*.y*ml", SearchOption.AllDirectories);

        Assert.NotEmpty(workflows);
        Assert.All(workflows, w =>
        {
            var text = File.ReadAllText(w);
            Assert.DoesNotContain("AiRun", text);
            Assert.DoesNotContain("ANTHROPIC_API_KEY", text);
        });
    }

    [Fact]
    public void The_CI_command_only_runs_tests()
    {
        var ci = File.ReadAllText(Path.Combine(Root(), ".github", "workflows", "ci.yml"));

        Assert.Contains("dotnet test RobotRescue.sln", ci);
        Assert.DoesNotContain("dotnet run", ci);
    }

    [Fact]
    public void The_game_project_does_not_use_the_AI_run_or_the_Anthropic_SDK()
    {
        var game = File.ReadAllText(Path.Combine(Root(), "game", "RobotRescue.csproj"));

        Assert.DoesNotContain("AiRun", game);
        Assert.DoesNotContain("Anthropic", game);
        Assert.Empty(Directory.GetFiles(Path.Combine(Root(), "game"), "*AiRun*", SearchOption.AllDirectories));
    }

    [Fact]
    public void The_core_library_does_not_know_the_Anthropic_SDK()
    {
        var core = File.ReadAllText(Path.Combine(Root(), "src", "RobotRescue.Core", "RobotRescue.Core.csproj"));

        Assert.DoesNotContain("Anthropic", core);
    }

    [Fact]
    public void No_source_or_document_holds_an_API_key()
    {
        var root = Root();
        var files = new[] { "src", "tools", "tests", "docs", "game", ".github" }
            .SelectMany(d => Directory.GetFiles(Path.Combine(root, d), "*.*", SearchOption.AllDirectories))
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                        && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                        && !f.Contains($"{Path.DirectorySeparatorChar}.godot{Path.DirectorySeparatorChar}")
                        && !f.Contains($"{Path.DirectorySeparatorChar}assets{Path.DirectorySeparatorChar}")
                        && !f.EndsWith("ShippingTests.cs", StringComparison.Ordinal)
                        && new[] { ".cs", ".csproj", ".md", ".yml", ".yaml", ".json", ".tscn", ".gd", ".po", ".cfg", ".ps1", ".sh" }.Contains(Path.GetExtension(f)));

        Assert.NotEmpty(files);
        Assert.All(files, f => Assert.DoesNotContain("sk-ant-", File.ReadAllText(f)));
    }

    [Fact]
    public void Reports_are_ignored_by_git_so_they_are_not_committed_by_accident()
    {
        var ignore = File.ReadAllText(Path.Combine(Root(), ".gitignore"));

        Assert.Contains("ai-run-reports/", ignore);
    }
}
