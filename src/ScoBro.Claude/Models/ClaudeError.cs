namespace ScoBro.Claude.Models;

/// <summary>
/// Represents an error returned by an operation against the Anthropic Messages API or produced
/// by the library itself. Consumers can inspect <see cref="Source"/> to distinguish API errors
/// from local failures such as network timeouts or deserialization problems.
/// </summary>
/// <param name="Code">A short machine-readable identifier for the error type (e.g., "authentication_error").</param>
/// <param name="Message">A human-readable description of what went wrong.</param>
/// <param name="Source">Whether the error originated from the API or from the library.</param>
public sealed record ClaudeError(string Code, string Message, ClaudeErrorSource Source);
