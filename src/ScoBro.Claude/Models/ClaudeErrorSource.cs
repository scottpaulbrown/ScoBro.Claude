namespace ScoBro.Claude.Models;

/// <summary>
/// Identifies where a <see cref="ClaudeError"/> originated — the Anthropic API or the library itself.
/// </summary>
public enum ClaudeErrorSource
{
    /// <summary>The error was returned by the Anthropic Messages API.</summary>
    Api,

    /// <summary>The error was produced internally by the library (e.g., network failure, parse error).</summary>
    Library
}
