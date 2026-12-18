using System.Text.Json;
using Anthropic;
using Anthropic.Models.Messages;

namespace RobotRescue.AiRun;

/// <summary>Plays with the real models, through the Anthropic SDK. This is the only class that costs money.</summary>
internal sealed class AnthropicModels(AnthropicClient client) : IModelFactory
{
    public IModelSession Create(ModelSpec model, string system, IReadOnlyList<ToolSpec> tools) =>
        new Session(client, model, system, tools);

    private sealed class Session : IModelSession
    {
        private const int MaxTokens = 16000;

        private readonly AnthropicClient _client;
        private readonly ModelSpec _model;
        private readonly string _system;
        private readonly List<ToolUnion> _tools;
        private readonly List<MessageParam> _messages = [];

        public Session(AnthropicClient client, ModelSpec model, string system, IReadOnlyList<ToolSpec> tools)
        {
            _client = client;
            _model = model;
            _system = system;
            _tools = tools.Select(ToTool).ToList();
        }

        public Task<ModelTurn> StartAsync(string message, CancellationToken cancellationToken)
        {
            _messages.Add(new UserMessageParam { Content = message });
            return SendAsync(cancellationToken);
        }

        public Task<ModelTurn> ContinueAsync(IReadOnlyList<ToolResult> results, CancellationToken cancellationToken)
        {
            // One tool_result for every tool_use of the turn, together in one user message.
            List<ContentBlockParam> blocks = results
                .Select(r => (ContentBlockParam)new ToolResultBlockParam { ToolUseID = r.CallId, Content = r.Text, IsError = r.IsError })
                .ToList();
            _messages.Add(new UserMessageParam { Content = blocks });
            return SendAsync(cancellationToken);
        }

        private async Task<ModelTurn> SendAsync(CancellationToken cancellationToken)
        {
            var response = await _client.Messages.Create(
                new MessageCreateParams
                {
                    Model = _model.Id,
                    MaxTokens = MaxTokens,
                    System = _system,
                    Tools = _tools,
                    Messages = _messages,
                    OutputConfig = new OutputConfig { Effort = _model.Effort == "high" ? Effort.High : Effort.Medium },
                },
                cancellationToken);

            // The whole reply goes back unchanged, thinking blocks included.
            _messages.Add(new AssistantMessageParam { Content = response.Content.Select(b => new ContentBlockParam(b.Json)).ToList() });

            var text = new List<string>();
            var calls = new List<ToolCall>();
            foreach (var block in response.Content)
            {
                if (block.TryPickText(out TextBlock? t))
                {
                    text.Add(t.Text);
                }
                else if (block.TryPickToolUse(out ToolUseBlock? use))
                {
                    calls.Add(new ToolCall(use.ID, use.Name, new Dictionary<string, JsonElement>(use.Input)));
                }
            }

            var stop = response.StopReason?.Value();
            var end = stop switch
            {
                StopReason.ToolUse when calls.Count > 0 => TurnEnd.ToolUse,
                StopReason.Refusal => TurnEnd.Refused,
                StopReason.MaxTokens => TurnEnd.Truncated,
                _ => TurnEnd.Finished,
            };
            // A tool call that was cut off can still look like a valid object, so it is never run.
            return new ModelTurn(string.Join("\n", text), end == TurnEnd.ToolUse ? calls : [], end, response.Usage.InputTokens, response.Usage.OutputTokens);
        }

        private static ToolUnion ToTool(ToolSpec spec)
        {
            var properties = new Dictionary<string, JsonElement>();
            var required = new List<string>();
            if (spec.Schema.ValueKind == JsonValueKind.Object)
            {
                if (spec.Schema.TryGetProperty("properties", out var props) && props.ValueKind == JsonValueKind.Object)
                {
                    foreach (var property in props.EnumerateObject())
                    {
                        properties[property.Name] = property.Value.Clone();
                    }
                }
                if (spec.Schema.TryGetProperty("required", out var req) && req.ValueKind == JsonValueKind.Array)
                {
                    required.AddRange(req.EnumerateArray().Select(r => r.GetString()!));
                }
            }
            return new Tool
            {
                Name = spec.Name,
                Description = spec.Description,
                InputSchema = new() { Properties = properties, Required = required },
            };
        }
    }
}
