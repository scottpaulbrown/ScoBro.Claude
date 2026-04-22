using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ScoBro.Claude.Messaging.Internal;

/// <summary>Outbound request body sent to POST /v1/messages.</summary>
internal sealed class AnthropicMessageRequest
{
    [JsonPropertyName("model")]
    public required string Model { get; init; }

    [JsonPropertyName("max_tokens")]
    public required int MaxTokens { get; init; }

    [JsonPropertyName("messages")]
    public required IReadOnlyList<AnthropicMessage> Messages { get; init; }

    [JsonPropertyName("system")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? System { get; init; }

    [JsonPropertyName("temperature")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Temperature { get; init; }

    [JsonPropertyName("stream")]
    public bool Stream { get; init; }

    [JsonPropertyName("tools")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<AnthropicTool>? Tools { get; init; }

    [JsonPropertyName("tool_choice")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public AnthropicToolChoice? ToolChoice { get; init; }
}

/// <summary>A single turn in the messages array.</summary>
internal sealed class AnthropicMessage
{
    [JsonPropertyName("role")]
    public required string Role { get; init; }

    [JsonPropertyName("content")]
    public required string Content { get; init; }
}

/// <summary>A tool definition passed to the model to elicit structured output.</summary>
internal sealed class AnthropicTool
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("description")]
    public required string Description { get; init; }

    [JsonPropertyName("input_schema")]
    public required JsonNode InputSchema { get; init; }
}

/// <summary>Forces the model to call a specific tool.</summary>
internal sealed class AnthropicToolChoice
{
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

/// <summary>Top-level non-streaming response from POST /v1/messages.</summary>
internal sealed class AnthropicMessageResponse
{
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("role")]
    public string? Role { get; init; }

    [JsonPropertyName("content")]
    public IReadOnlyList<AnthropicContentBlock>? Content { get; init; }

    [JsonPropertyName("stop_reason")]
    public string? StopReason { get; init; }

    [JsonPropertyName("error")]
    public AnthropicApiError? Error { get; init; }
}

/// <summary>A content block within a message response (text or tool_use).</summary>
internal sealed class AnthropicContentBlock
{
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("input")]
    public JsonNode? Input { get; init; }
}

/// <summary>Error payload returned when the API responds with a non-2xx status.</summary>
internal sealed class AnthropicApiError
{
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("message")]
    public string? Message { get; init; }
}

/// <summary>Envelope for an error-type top-level response body.</summary>
internal sealed class AnthropicErrorResponse
{
    [JsonPropertyName("error")]
    public AnthropicApiError? Error { get; init; }
}

/// <summary>Relevant fields from a streaming content_block_delta event data payload.</summary>
internal sealed class AnthropicStreamDelta
{
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("delta")]
    public AnthropicDelta? Delta { get; init; }

    [JsonPropertyName("index")]
    public int Index { get; init; }
}

/// <summary>The delta payload inside a content_block_delta event.</summary>
internal sealed class AnthropicDelta
{
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("text")]
    public string? Text { get; init; }
}

/// <summary>Relevant fields from a streaming message_delta event data payload.</summary>
internal sealed class AnthropicMessageDelta
{
    [JsonPropertyName("delta")]
    public AnthropicMessageDeltaPayload? Delta { get; init; }
}

/// <summary>The delta payload inside a message_delta event.</summary>
internal sealed class AnthropicMessageDeltaPayload
{
    [JsonPropertyName("stop_reason")]
    public string? StopReason { get; init; }
}
