using NUnit.Framework;
using ScoBro.Claude.Models;

namespace ScoBro.Claude.Tests.Models;

[TestFixture]
public class ConversationContextTests
{
    // ── Initial state ──────────────────────────────────────────────────────

    [Test]
    public void Constructor_Default_CreatesContextWithNoMessages()
    {
        // Act
        var context = new ConversationContext();

        // Assert
        Assert.That(context.Messages, Is.Empty);
    }

    // ── WithUserMessage ────────────────────────────────────────────────────

    [Test]
    public void WithUserMessage_EmptyContext_ReturnsNewContextWithOneUserMessage()
    {
        // Arrange
        var original = new ConversationContext();

        // Act
        var updated = original.WithUserMessage("Hello!");

        // Assert
        Assert.That(updated.Messages, Has.Count.EqualTo(1));
        Assert.That(updated.Messages[0].Role, Is.EqualTo("user"));
        Assert.That(updated.Messages[0].Content, Is.EqualTo("Hello!"));
    }

    [Test]
    public void WithUserMessage_DoesNotMutateOriginalContext()
    {
        // Arrange
        var original = new ConversationContext();

        // Act
        _ = original.WithUserMessage("Hello!");

        // Assert
        Assert.That(original.Messages, Is.Empty);
    }

    // ── WithAssistantMessage ───────────────────────────────────────────────

    [Test]
    public void WithAssistantMessage_EmptyContext_ReturnsNewContextWithOneAssistantMessage()
    {
        // Arrange
        var original = new ConversationContext();

        // Act
        var updated = original.WithAssistantMessage("I am Claude.");

        // Assert
        Assert.That(updated.Messages, Has.Count.EqualTo(1));
        Assert.That(updated.Messages[0].Role, Is.EqualTo("assistant"));
        Assert.That(updated.Messages[0].Content, Is.EqualTo("I am Claude."));
    }

    [Test]
    public void WithAssistantMessage_DoesNotMutateOriginalContext()
    {
        // Arrange
        var original = new ConversationContext();

        // Act
        _ = original.WithAssistantMessage("I am Claude.");

        // Assert
        Assert.That(original.Messages, Is.Empty);
    }

    // ── Accumulation across turns ──────────────────────────────────────────

    [Test]
    public void WithUserMessage_ThenWithAssistantMessage_BuildsCorrectHistory()
    {
        // Arrange
        var context = new ConversationContext();

        // Act
        context = context
            .WithUserMessage("What is 2+2?")
            .WithAssistantMessage("4.")
            .WithUserMessage("And 3+3?")
            .WithAssistantMessage("6.");

        // Assert
        Assert.That(context.Messages, Has.Count.EqualTo(4));
        Assert.That(context.Messages[0], Is.EqualTo(new ConversationMessage("user", "What is 2+2?")));
        Assert.That(context.Messages[1], Is.EqualTo(new ConversationMessage("assistant", "4.")));
        Assert.That(context.Messages[2], Is.EqualTo(new ConversationMessage("user", "And 3+3?")));
        Assert.That(context.Messages[3], Is.EqualTo(new ConversationMessage("assistant", "6.")));
    }

    [Test]
    public void Messages_AfterMultipleAppends_AreInInsertionOrder()
    {
        // Arrange
        var context = new ConversationContext();

        // Act
        for (var i = 1; i <= 5; i++)
        {
            context = context
                .WithUserMessage($"User turn {i}")
                .WithAssistantMessage($"Assistant turn {i}");
        }

        // Assert
        Assert.That(context.Messages, Has.Count.EqualTo(10));

        for (var i = 0; i < 10; i += 2)
        {
            Assert.That(context.Messages[i].Role, Is.EqualTo("user"));
            Assert.That(context.Messages[i + 1].Role, Is.EqualTo("assistant"));
        }
    }

    // ── Immutability guarantees ────────────────────────────────────────────

    [Test]
    public void WithUserMessage_ReturnedContext_IsDistinctInstance()
    {
        // Arrange
        var original = new ConversationContext();

        // Act
        var updated = original.WithUserMessage("Hello!");

        // Assert
        Assert.That(updated, Is.Not.SameAs(original));
    }

    [Test]
    public void WithAssistantMessage_ReturnedContext_IsDistinctInstance()
    {
        // Arrange
        var original = new ConversationContext();

        // Act
        var updated = original.WithAssistantMessage("Hi!");

        // Assert
        Assert.That(updated, Is.Not.SameAs(original));
    }

    [Test]
    public void BranchingContexts_AreIndependent()
    {
        // Arrange
        var root = new ConversationContext().WithUserMessage("Root question");

        // Act — branch from the same root
        var branch1 = root.WithAssistantMessage("Branch 1 answer");
        var branch2 = root.WithAssistantMessage("Branch 2 answer");

        // Assert — each branch has only two messages and the root is unchanged
        Assert.That(root.Messages, Has.Count.EqualTo(1));
        Assert.That(branch1.Messages, Has.Count.EqualTo(2));
        Assert.That(branch2.Messages, Has.Count.EqualTo(2));
        Assert.That(branch1.Messages[1].Content, Is.EqualTo("Branch 1 answer"));
        Assert.That(branch2.Messages[1].Content, Is.EqualTo("Branch 2 answer"));
    }
}
