using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RobotRescue.TestMcp;

// An MCP server over stdio that lets an AI agent play Home Rock without the game screens.
// Log lines go to stderr, because stdout carries the protocol.
var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Services.AddRobotRescue().WithStdioServerTransport();
await builder.Build().RunAsync();
