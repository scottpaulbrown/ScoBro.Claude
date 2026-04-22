namespace ScoBro.Claude.Configuration;

/// <summary>
/// Top-level options object for the ScoBro.Claude library, covering both the CLI session and
/// the Messages API client. Bind this from <c>appsettings.json</c> under the
/// <see cref="SectionName"/> key via <c>services.AddScoBroClaude(configuration)</c>.
/// </summary>
public sealed class ScoBroClaudeOptions
{
    /// <summary>The default <c>appsettings.json</c> section name for this options object.</summary>
    public const string SectionName = "ScoBroClaude";

    /// <summary>
    /// Gets or sets the Anthropic API key used to authenticate against the Messages API.
    /// Required; registration will throw at startup if this is absent or empty.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the default settings for the Messages API client. These values apply to
    /// every request unless overridden per-call via <c>MessageRequestOptions</c>.
    /// </summary>
    public ClaudeMessageClientOptions MessageClient { get; set; } = new();
}
