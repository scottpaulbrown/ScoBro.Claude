namespace ScoBro.Claude.Configuration;

/// <summary>
/// Default settings applied to every request made by <c>IClaudeMessageClient</c>.
/// Any of these values can be overridden per-request via <c>MessageRequestOptions</c>.
/// </summary>
public sealed class ClaudeMessageClientOptions
{
    /// <summary>
    /// Gets or sets the default Claude model identifier used when no per-request override is supplied.
    /// Defaults to <c>claude-sonnet-4-6</c>.
    /// </summary>
    public string Model { get; set; } = "claude-sonnet-4-6";

    /// <summary>
    /// Gets or sets the default system prompt sent with every request. <see langword="null"/> means
    /// no system prompt is added unless overridden per-request.
    /// </summary>
    public string? SystemPrompt { get; set; }

    /// <summary>
    /// Gets or sets the default maximum number of output tokens. When <see langword="null"/>, the
    /// library uses a conservative built-in default of 1024.
    /// </summary>
    public int? MaxTokens { get; set; }

    /// <summary>
    /// Gets or sets the default sampling temperature. When <see langword="null"/>, the Anthropic
    /// API applies its own default.
    /// </summary>
    public double? Temperature { get; set; }
}
