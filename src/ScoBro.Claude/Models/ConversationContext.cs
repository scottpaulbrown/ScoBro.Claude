namespace ScoBro.Claude.Models;

/// <summary>
/// Holds the ordered message history for a multi-turn conversation. <see cref="ConversationContext"/>
/// is immutable — each <c>With*</c> call returns a new instance with the appended message, leaving
/// the original unchanged. The caller owns the context and passes it between turns.
/// </summary>
public sealed class ConversationContext
{
    private readonly IReadOnlyList<ConversationMessage> _messages;

    /// <summary>Initializes an empty <see cref="ConversationContext"/> with no prior history.</summary>
    public ConversationContext()
    {
        _messages = Array.Empty<ConversationMessage>();
    }

    private ConversationContext(IReadOnlyList<ConversationMessage> messages)
    {
        _messages = messages;
    }

    /// <summary>Gets the ordered list of messages accumulated across turns.</summary>
    public IReadOnlyList<ConversationMessage> Messages => _messages;

    /// <summary>
    /// Returns a new <see cref="ConversationContext"/> with a user message appended to the history.
    /// </summary>
    /// <param name="content">The text content of the user's message.</param>
    /// <returns>A new context containing the appended message.</returns>
    public ConversationContext WithUserMessage(string content)
        => Append(new ConversationMessage("user", content));

    /// <summary>
    /// Returns a new <see cref="ConversationContext"/> with an assistant message appended to the history.
    /// </summary>
    /// <param name="content">The text content of the assistant's message.</param>
    /// <returns>A new context containing the appended message.</returns>
    public ConversationContext WithAssistantMessage(string content)
        => Append(new ConversationMessage("assistant", content));

    private ConversationContext Append(ConversationMessage message)
    {
        var updated = new List<ConversationMessage>(_messages.Count + 1);
        updated.AddRange(_messages);
        updated.Add(message);
        return new ConversationContext(updated);
    }
}
