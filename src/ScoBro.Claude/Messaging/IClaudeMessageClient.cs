using ScoBro.Claude.Models;

namespace ScoBro.Claude.Messaging;

/// <summary>
/// Provides chat completion against the Anthropic Messages API. Supports stateless single-turn
/// requests, opt-in multi-turn via <see cref="ConversationContext"/>, structured JSON output
/// derived from C# types, streaming, and cancellation on every method.
/// </summary>
public interface IClaudeMessageClient
{
    /// <summary>
    /// Sends a single-turn prompt with no history and returns the full text response.
    /// </summary>
    /// <param name="prompt">The user's prompt text.</param>
    /// <param name="options">Per-request overrides for model, system prompt, and tuning parameters.</param>
    /// <param name="cancellationToken">Token used to cancel the in-flight request.</param>
    /// <returns>
    /// A <see cref="ClaudeResult"/> that is successful and contains the model's text on success,
    /// or carries a <see cref="ClaudeError"/> on failure. Never throws for expected API errors.
    /// </returns>
    Task<ClaudeResult> SendAsync(
        string prompt,
        MessageRequestOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a single-turn prompt and deserializes the model's response into
    /// <typeparamref name="TResponse"/> using a JSON schema derived from the type via reflection.
    /// </summary>
    /// <typeparam name="TResponse">
    /// The C# type into which the model's structured JSON output will be deserialized.
    /// </typeparam>
    /// <param name="prompt">The user's prompt text.</param>
    /// <param name="options">Per-request overrides for model, system prompt, and tuning parameters.</param>
    /// <param name="cancellationToken">Token used to cancel the in-flight request.</param>
    /// <returns>
    /// A <see cref="ClaudeResult{TResponse}"/> that on success carries both the raw text and the
    /// deserialized <typeparamref name="TResponse"/>, or a <see cref="ClaudeError"/> on failure.
    /// </returns>
    Task<ClaudeResult<TResponse>> SendAsync<TResponse>(
        string prompt,
        MessageRequestOptions? options = null,
        CancellationToken cancellationToken = default)
        where TResponse : class;

    /// <summary>
    /// Sends a single-turn prompt with a caller-supplied raw JSON schema string as an escape hatch
    /// when schema derivation from a C# type is insufficient.
    /// </summary>
    /// <param name="prompt">The user's prompt text.</param>
    /// <param name="jsonSchema">A valid JSON Schema string describing the expected response shape.</param>
    /// <param name="options">Per-request overrides for model, system prompt, and tuning parameters.</param>
    /// <param name="cancellationToken">Token used to cancel the in-flight request.</param>
    /// <returns>
    /// A <see cref="ClaudeResult"/> carrying the raw JSON string on success, or a
    /// <see cref="ClaudeError"/> on failure.
    /// </returns>
    Task<ClaudeResult> SendAsync(
        string prompt,
        string jsonSchema,
        MessageRequestOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a prompt within an existing multi-turn conversation and returns both the result and
    /// the updated context. The caller appends the returned context to the next turn.
    /// </summary>
    /// <param name="prompt">The user's prompt text for this turn.</param>
    /// <param name="context">
    /// The conversation history from prior turns. The library appends the new user and assistant
    /// messages and returns the updated context; the original is not mutated.
    /// </param>
    /// <param name="options">Per-request overrides for model, system prompt, and tuning parameters.</param>
    /// <param name="cancellationToken">Token used to cancel the in-flight request.</param>
    /// <returns>
    /// A tuple of the <see cref="ClaudeResult"/> for this turn and the updated
    /// <see cref="ConversationContext"/> that includes the new exchange.
    /// </returns>
    Task<(ClaudeResult Result, ConversationContext UpdatedContext)> SendAsync(
        string prompt,
        ConversationContext context,
        MessageRequestOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Streams the model's response to a single-turn prompt, yielding <see cref="ClaudeStreamEvent"/>
    /// instances as they arrive. Consumers switch on the concrete event type to handle deltas,
    /// completion, and errors.
    /// </summary>
    /// <param name="prompt">The user's prompt text.</param>
    /// <param name="options">Per-request overrides for model, system prompt, and tuning parameters.</param>
    /// <param name="cancellationToken">Token used to cancel the stream.</param>
    /// <returns>An async sequence of <see cref="ClaudeStreamEvent"/> instances.</returns>
    IAsyncEnumerable<ClaudeStreamEvent> StreamAsync(
        string prompt,
        MessageRequestOptions? options = null,
        CancellationToken cancellationToken = default);
}
