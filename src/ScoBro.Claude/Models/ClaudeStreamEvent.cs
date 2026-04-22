namespace ScoBro.Claude.Models;

/// <summary>
/// Base type for all streaming events emitted by <c>IClaudeMessageClient.StreamAsync</c>.
/// Consumers switch on the concrete type to handle each event kind.
/// </summary>
public abstract record ClaudeStreamEvent;

/// <summary>
/// Emitted for each incremental text fragment received during streaming. Concatenating all
/// <see cref="Delta"/> values in order reconstructs the full model response.
/// </summary>
/// <param name="Delta">The incremental text fragment for this event.</param>
public sealed record TextDeltaEvent(string Delta) : ClaudeStreamEvent;

/// <summary>
/// Emitted once when the model finishes generating. <see cref="FullContent"/> is the complete
/// text assembled from all preceding <see cref="TextDeltaEvent"/> deltas.
/// </summary>
/// <param name="FullContent">The complete text response from the model.</param>
/// <param name="StopReason">
/// The reason the model stopped generating (e.g., <c>"end_turn"</c>, <c>"max_tokens"</c>).
/// </param>
public sealed record MessageCompleteEvent(string FullContent, string StopReason) : ClaudeStreamEvent;

/// <summary>
/// Emitted when an error occurs during streaming. No further events will be produced after
/// this event for the current stream.
/// </summary>
/// <param name="Error">The error detail describing what went wrong.</param>
public sealed record ErrorEvent(ClaudeError Error) : ClaudeStreamEvent;
