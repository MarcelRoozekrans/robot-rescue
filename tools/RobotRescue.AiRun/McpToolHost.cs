using System.IO.Pipelines;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using RobotRescue.TestMcp;

namespace RobotRescue.AiRun;

/// <summary>
/// The test interface, started inside this process: the same MCP server as <c>tools/RobotRescue.TestMcp</c> and a real
/// MCP client, joined by in-memory pipes. Every call goes over the MCP protocol.
/// </summary>
internal sealed class McpToolHost : IToolHost, IAsyncDisposable
{
    private readonly IHost _host;
    private readonly McpClient _client;

    private McpToolHost(IHost host, McpClient client)
    {
        _host = host;
        _client = client;
    }

    public static async Task<McpToolHost> StartAsync(CancellationToken cancellationToken)
    {
        Pipe toServer = new(), toClient = new();
        var builder = Host.CreateApplicationBuilder();
        builder.Services.AddRobotRescue().WithStreamServerTransport(toServer.Reader.AsStream(), toClient.Writer.AsStream());
        var host = builder.Build();
        await host.StartAsync(cancellationToken);
        var client = await McpClient.CreateAsync(
            new StreamClientTransport(toServer.Writer.AsStream(), toClient.Reader.AsStream()),
            cancellationToken: cancellationToken);
        return new McpToolHost(host, client);
    }

    public async Task<IReadOnlyList<ToolSpec>> ListToolsAsync(CancellationToken cancellationToken)
    {
        var tools = await _client.ListToolsAsync(cancellationToken: cancellationToken);
        return tools.Select(t => new ToolSpec(t.Name, t.Description ?? "", t.JsonSchema)).ToList();
    }

    public async Task<string> CallAsync(string tool, IReadOnlyDictionary<string, JsonElement> arguments, CancellationToken cancellationToken)
    {
        var values = arguments.ToDictionary(a => a.Key, a => (object?)a.Value);
        var result = await _client.CallToolAsync(tool, values, cancellationToken: cancellationToken);
        var text = string.Join("\n", result.Content.OfType<TextContentBlock>().Select(b => b.Text));
        return result.IsError == true && !text.StartsWith("Error", StringComparison.Ordinal) ? $"Error: {text}" : text;
    }

    public async ValueTask DisposeAsync()
    {
        await _client.DisposeAsync();
        await _host.StopAsync();
        _host.Dispose();
    }
}
