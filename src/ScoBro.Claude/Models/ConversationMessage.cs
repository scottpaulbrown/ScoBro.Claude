namespace ScoBro.Claude.Models;

/// <summary>
/// An immutable message within a <see cref="ConversationContext"/>, pairing a speaker role
/// with its text content.
/// </summary>
/// <param name="Role">The speaker role, either <c>"user"</c> or <c>"assistant"</c>.</param>
/// <param name="Content">The text content of the message.</param>
public sealed record ConversationMessage(string Role, string Content);
