using System.IO.Pipelines;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using RobotRescue.Core.Levels;
using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Solver;
using RobotRescue.TestMcp;

namespace RobotRescue.TestMcp.Tests;

/// <summary>Talks to the real server with a real MCP client, over in-memory pipes and the MCP protocol.</summary>
public class ServerTests : IAsyncLifetime
{
    private readonly Pipe _toServer = new();
    private readonly Pipe _toClient = new();
    private IHost _host = null!;
    private McpClient _client = null!;

    public async Task InitializeAsync()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Services.AddRobotRescue().WithStreamServerTransport(_toServer.Reader.AsStream(), _toClient.Writer.AsStream());
        _host = builder.Build();
        await _host.StartAsync();
        _client = await McpClient.CreateAsync(new StreamClientTransport(_toServer.Writer.AsStream(), _toClient.Reader.AsStream()));
    }

    public async Task DisposeAsync()
    {
        await _client.DisposeAsync();
        await _host.StopAsync();
        _host.Dispose();
    }

    private async Task<string> Call(string tool, Dictionary<string, object?>? arguments = null)
    {
        var result = await _client.CallToolAsync(tool, arguments);
        Assert.NotEqual(true, result.IsError);
        return string.Join("\n", result.Content.OfType<TextContentBlock>().Select(b => b.Text));
    }

    [Fact]
    public async Task The_server_offers_exactly_the_seven_tools()
    {
        var tools = await _client.ListToolsAsync();

        Assert.Equal(
            ["get_grid", "get_hint", "get_station", "list_puzzles", "move", "reset_puzzle", "start_puzzle"],
            tools.Select(t => t.Name).Order().ToArray());
        Assert.All(tools, t => Assert.False(string.IsNullOrWhiteSpace(t.Description)));
    }

    [Fact]
    public async Task The_move_tool_asks_for_a_direction_and_start_puzzle_for_an_optional_number()
    {
        var tools = await _client.ListToolsAsync();

        var move = tools.Single(t => t.Name == "move").JsonSchema.GetRawText();
        var start = tools.Single(t => t.Name == "start_puzzle").JsonSchema.GetRawText();

        Assert.Contains("\"direction\"", move);
        Assert.Contains("\"required\":[\"direction\"]", move.Replace(" ", ""));
        Assert.Contains("\"number\"", start);
        Assert.DoesNotContain("\"required\"", start);
    }

    [Fact]
    public async Task A_whole_puzzle_can_be_played_through_the_protocol_and_ends_like_the_core_does()
    {
        var definition = HomeRockPuzzles.All[0].Definition;
        var started = await Call("start_puzzle", new() { ["number"] = 1 });
        Assert.StartsWith("Started puzzle 1 of 8: first-steps", started);

        var direct = new PuzzleGame(definition);
        foreach (var move in PuzzleSolver.Solve(definition).Moves)
        {
            await Call("move", new() { ["direction"] = move.ToString().ToLowerInvariant() });
            direct.Move(move);
        }

        Assert.Equal(GridText.Render(definition, direct.State), await Call("get_grid"));
    }

    [Fact]
    public async Task The_station_changes_through_the_protocol_when_a_robot_is_rescued()
    {
        Assert.Contains("Rescued robots: none.", await Call("get_station"));

        foreach (var number in new[] { 1, 2 })
        {
            await Call("start_puzzle", new() { ["number"] = number });
            foreach (var move in PuzzleSolver.Solve(HomeRockPuzzles.All[number - 1].Definition).Moves)
            {
                await Call("move", new() { ["direction"] = move.ToString().ToLowerInvariant() });
            }
        }

        Assert.Contains("1. landing-pad: open, robot robot-1", await Call("get_station"));
    }

    [Fact]
    public async Task Tool_replies_for_wrong_requests_are_readable_text_and_not_protocol_errors()
    {
        var answer = await Call("move", new() { ["direction"] = "up" });

        Assert.StartsWith("Error: no puzzle is started", answer);
    }

    [Fact]
    public async Task The_list_and_the_hint_work_over_the_protocol()
    {
        Assert.Contains("1. first-steps", await Call("list_puzzles"));

        await Call("start_puzzle");
        Assert.StartsWith("Hint: move ", await Call("get_hint"));
        Assert.StartsWith("Puzzle 1 is back at its start.", await Call("reset_puzzle"));
    }
}
