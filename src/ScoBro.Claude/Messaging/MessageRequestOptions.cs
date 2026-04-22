namespace ScoBro.Claude.Messaging;

/// <summary>
/// Per-request overrides for model, system prompt, and tuning parameters. Any property left
/// <see langword="null"/> falls back to the value configured on <c>ClaudeMessageClientOptions</c>.
/// </summary>
public sealed class MessageRequestOptions
{
    /// <summary>
    /// Gets or sets a model identifier that overrides the client-level default for this request only.
    /// </summary>
    public string? Model { get; init; }

    /// <summary>
    /// Gets or sets a system prompt that overrides the client-level default for this request only.
    /// </summary>
    public string? SystemPrompt { get; init; }

    /// <summary>
    /// Gets or sets the maximum number of output tokens for this request, overriding the client-level default.
    /// </summary>
    public int? MaxTokens { get; init; }

    /// <summary>
    /// Gets or sets the sampling temperature for this request, overriding the client-level default.
    /// </summary>
    public double? Temperature { get; init; }
}
