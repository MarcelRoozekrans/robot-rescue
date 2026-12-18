namespace RobotRescue.TestMcp.Tests;

/// <summary>The test server is for testers and must not end up in the app that ships to the phone.</summary>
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
    public void The_game_project_does_not_use_the_test_server()
    {
        var game = File.ReadAllText(Path.Combine(Root(), "game", "RobotRescue.csproj"));

        Assert.DoesNotContain("TestMcp", game);
        Assert.DoesNotContain("ModelContextProtocol", game);
    }

    [Fact]
    public void The_test_server_lives_outside_the_game_folder()
    {
        Assert.True(File.Exists(Path.Combine(Root(), "tools", "RobotRescue.TestMcp", "RobotRescue.TestMcp.csproj")));
        Assert.Empty(Directory.GetFiles(Path.Combine(Root(), "game"), "*TestMcp*", SearchOption.AllDirectories));
    }

    [Fact]
    public void The_core_library_knows_nothing_about_the_test_server_or_the_protocol()
    {
        var core = File.ReadAllText(Path.Combine(Root(), "src", "RobotRescue.Core", "RobotRescue.Core.csproj"));

        Assert.DoesNotContain("TestMcp", core);
        Assert.DoesNotContain("ModelContextProtocol", core);
    }

    [Fact]
    public void The_test_server_uses_the_core_library_and_not_the_other_way_round()
    {
        var server = File.ReadAllText(Path.Combine(Root(), "tools", "RobotRescue.TestMcp", "RobotRescue.TestMcp.csproj"));

        Assert.Contains("RobotRescue.Core.csproj", server);
    }
}
