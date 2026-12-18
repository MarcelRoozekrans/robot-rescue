using System.Net;
using System.Text;
using System.Text.Json;
using Anthropic;

namespace RobotRescue.AiRun.Tests;

/// <summary>
/// The real adapter, with the real SDK, against a small HTTP server in this process that answers like the API.
/// It checks what the adapter sends and how it reads the answers, and costs nothing.
/// </summary>
public sealed class AnthropicModelsTests : IAsyncLifetime
{
    private readonly HttpListener _listener = new();
    private readonly Queue<string> _answers = new();
    private readonly List<JsonDocument> _requests = [];
    private readonly List<string> _paths = [];
    private readonly List<string?> _keys = [];
    private string _url = "";
    private Task _serving = Task.CompletedTask;

    public Task InitializeAsync()
    {
        var port = new Random().Next(20000, 40000);
        for (var attempt = 0; ; attempt++)
        {
            _url = $"http://127.0.0.1:{port + attempt}/";
            try
            {
                _listener.Prefixes.Add(_url);
                _listener.Start();
                break;
            }
            catch (HttpListenerException) when (attempt < 20)
            {
                _listener.Prefixes.Clear();
            }
        }
        _serving = Task.Run(Serve);
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _listener.Close();
        await _serving;
    }

    private async Task Serve()
    {
        while (_listener.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (Exception ex) when (ex is HttpListenerException or ObjectDisposedException)
            {
                return;
            }

            using var reader = new StreamReader(context.Request.InputStream, Encoding.UTF8);
            _requests.Add(JsonDocument.Parse(await reader.ReadToEndAsync()));
            _paths.Add(context.Request.Url!.AbsolutePath);
            _keys.Add(context.Request.Headers["Authorization"]);

            var body = Encoding.UTF8.GetBytes(_answers.Dequeue());
            context.Response.ContentType = "application/json";
            context.Response.ContentLength64 = body.Length;
            await context.Response.OutputStream.WriteAsync(body);
            context.Response.Close();
        }
    }

    private static string Answer(string content, string stopReason, int input = 100, int output = 20) => $$$"""
        {"id":"msg_test","type":"message","role":"assistant","model":"claude-haiku-5-5","content":{{{content}}},
         "stop_reason":"{{{stopReason}}}","stop_sequence":null,
         "usage":{"input_tokens":{{{input}}},"output_tokens":{{{output}}},"cache_creation_input_tokens":0,"cache_read_input_tokens":0}}
        """;

    private IModelSession Session(ModelSpec model)
    {
        AnthropicClient client = new() { ApiKey = "test-key", BaseUrl = _url, MaxRetries = 0 };
        var schema = JsonDocument.Parse("""{"type":"object","properties":{"direction":{"type":"string","description":"up, down, left or right"}},"required":["direction"]}""").RootElement;
        return new AnthropicModels(client).Create(model, "You are a tester.", [new ToolSpec("move", "Moves Bolt.", schema), new ToolSpec("get_grid", "Shows the grid.", JsonDocument.Parse("""{"type":"object","properties":{}}""").RootElement)]);
    }

    [Fact]
    public async Task A_tool_call_and_its_result_make_two_requests_with_the_history_between_them()
    {
        _answers.Enqueue(Answer("""[{"type":"text","text":"I will go down."},{"type":"tool_use","id":"toolu_1","name":"move","input":{"direction":"down"}}]""", "tool_use", 120, 30));
        _answers.Enqueue(Answer("""[{"type":"text","text":"Solved it."}]""", "end_turn", 180, 10));
        var session = Session(Models.Haiku);

        var first = await session.StartAsync("Solve puzzle 1.", CancellationToken.None);
        var second = await session.ContinueAsync([new ToolResult("toolu_1", "Moved down.", false)], CancellationToken.None);

        Assert.Equal(TurnEnd.ToolUse, first.End);
        Assert.Equal("I will go down.", first.Text);
        var call = Assert.Single(first.Calls);
        Assert.Equal(("toolu_1", "move"), (call.Id, call.Name));
        Assert.Equal("down", call.Arguments["direction"].GetString());
        Assert.Equal((120, 30), (first.InputTokens, first.OutputTokens));

        Assert.Equal(TurnEnd.Finished, second.End);
        Assert.Empty(second.Calls);
        Assert.Equal("Solved it.", second.Text);
        Assert.Equal((180, 10), (second.InputTokens, second.OutputTokens));

        var messages = _requests[1].RootElement.GetProperty("messages");
        Assert.Equal(3, messages.GetArrayLength());
        Assert.Equal("user", messages[0].GetProperty("role").GetString());
        Assert.Equal("assistant", messages[1].GetProperty("role").GetString());
        var echoed = messages[1].GetProperty("content");
        Assert.Equal("tool_use", echoed[1].GetProperty("type").GetString());
        Assert.Equal("toolu_1", echoed[1].GetProperty("id").GetString());
        var result = messages[2].GetProperty("content")[0];
        Assert.Equal("tool_result", result.GetProperty("type").GetString());
        Assert.Equal("toolu_1", result.GetProperty("tool_use_id").GetString());
        Assert.Equal("Moved down.", result.GetProperty("content").GetString());
    }

    [Fact]
    public async Task The_request_names_the_model_the_system_prompt_the_tools_and_the_effort()
    {
        _answers.Enqueue(Answer("""[{"type":"text","text":"ok"}]""", "end_turn"));
        _answers.Enqueue(Answer("""[{"type":"text","text":"ok"}]""", "end_turn"));

        await Session(Models.Haiku).StartAsync("Hello.", CancellationToken.None);
        await Session(Models.Sonnet).StartAsync("Hello.", CancellationToken.None);

        var haiku = _requests[0].RootElement;
        var sonnet = _requests[1].RootElement;
        Assert.Equal("/v1/messages", _paths[0]);
        Assert.Equal("Bearer test-key", _keys[0]);
        Assert.Equal("claude-haiku-5-5", haiku.GetProperty("model").GetString());
        Assert.Equal("claude-sonnet-5-5", sonnet.GetProperty("model").GetString());
        Assert.Equal("You are a tester.", haiku.GetProperty("system").GetString());
        Assert.Equal("medium", haiku.GetProperty("output_config").GetProperty("effort").GetString());
        Assert.Equal("high", sonnet.GetProperty("output_config").GetProperty("effort").GetString());
        Assert.False(haiku.TryGetProperty("tool_choice", out _), "forced tool use is not allowed on these models");
        Assert.False(haiku.TryGetProperty("thinking", out _), "thinking is left at the model default");

        var tools = haiku.GetProperty("tools");
        Assert.Equal(["move", "get_grid"], tools.EnumerateArray().Select(t => t.GetProperty("name").GetString()!).ToArray());
        var move = tools[0];
        Assert.Equal("Moves Bolt.", move.GetProperty("description").GetString());
        Assert.Equal("object", move.GetProperty("input_schema").GetProperty("type").GetString());
        Assert.Equal("string", move.GetProperty("input_schema").GetProperty("properties").GetProperty("direction").GetProperty("type").GetString());
        Assert.Equal("direction", move.GetProperty("input_schema").GetProperty("required")[0].GetString());
    }

    [Fact]
    public async Task Several_tool_calls_in_one_turn_are_answered_in_one_user_message()
    {
        _answers.Enqueue(Answer("""[{"type":"tool_use","id":"toolu_1","name":"move","input":{"direction":"down"}},{"type":"tool_use","id":"toolu_2","name":"move","input":{"direction":"right"}}]""", "tool_use"));
        _answers.Enqueue(Answer("""[{"type":"text","text":"ok"}]""", "end_turn"));
        var session = Session(Models.Haiku);

        var first = await session.StartAsync("Go.", CancellationToken.None);
        await session.ContinueAsync([new ToolResult("toolu_1", "one", false), new ToolResult("toolu_2", "Error: two", true)], CancellationToken.None);

        Assert.Equal(["toolu_1", "toolu_2"], first.Calls.Select(c => c.Id));
        var results = _requests[1].RootElement.GetProperty("messages")[2].GetProperty("content");
        Assert.Equal(2, results.GetArrayLength());
        Assert.Equal("toolu_2", results[1].GetProperty("tool_use_id").GetString());
        Assert.True(results[1].GetProperty("is_error").GetBoolean());
    }

    [Fact]
    public async Task A_refusal_and_a_cut_off_answer_are_told_apart_from_a_finished_one()
    {
        _answers.Enqueue(Answer("[]", "refusal"));
        _answers.Enqueue(Answer("""[{"type":"text","text":"partial"}]""", "max_tokens"));
        _answers.Enqueue(Answer("""[{"type":"tool_use","id":"toolu_1","name":"move","input":{"direction":"up"}}]""", "max_tokens"));

        var refused = await Session(Models.Haiku).StartAsync("Go.", CancellationToken.None);
        var cut = await Session(Models.Haiku).StartAsync("Go.", CancellationToken.None);
        var cutCall = await Session(Models.Haiku).StartAsync("Go.", CancellationToken.None);

        Assert.Equal(TurnEnd.Refused, refused.End);
        Assert.Equal(TurnEnd.Truncated, cut.End);
        Assert.Equal(TurnEnd.Truncated, cutCall.End);
        Assert.Empty(cutCall.Calls);
    }
}
