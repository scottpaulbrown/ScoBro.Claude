using NUnit.Framework;
using ScoBro.Claude.IntegrationTests.Infrastructure;
using ScoBro.Claude.Messaging;

namespace ScoBro.Claude.IntegrationTests.Messaging;

/// <summary>
/// Smoke tests that exercise <see cref="IClaudeMessageClient"/> against the live Anthropic
/// Messages API. These tests validate end-to-end wiring of <c>ScoBroClaudeOptions</c>, the DI
/// registration, and the HTTP client. They require a valid API key and must not run in standard
/// CI pipelines without one — see <see cref="IntegrationTestBase"/> for the skip behaviour.
/// </summary>
[TestFixture]
public class MessagesApiSmokeTests : IntegrationTestBase
{
    /// <summary>
    /// Sends a minimal one-word prompt and asserts that the API returns a successful,
    /// non-empty response, confirming that authentication, serialisation, and result
    /// mapping all work against the real endpoint.
    /// </summary>
    [Test]
    public async Task SendAsync_WithMinimalPrompt_ReturnsNonEmptySuccessfulResponse()
    {
        // Arrange
        const string prompt = "Reply with a single word: hello";
        var options = new MessageRequestOptions { MaxTokens = 16 };

        // Act
        var result = await MessageClient.SendAsync(prompt, options);

        // Assert
        Assert.That(result.IsSuccess, Is.True,
            () => $"Expected a successful response but received an error — " +
                  $"Code: {result.Error?.Code}, Message: {result.Error?.Message}");

        Assert.That(result.Content, Is.Not.Null.And.Not.Empty,
            "Expected the API to return non-empty content.");
    }

    /// <summary>
    /// Sends a prompt that requests a structured JSON response and asserts that the API returns
    /// a successful result whose content deserialises into the expected <see cref="GreetingResponse"/>
    /// shape, confirming that schema derivation, tool-use wiring, and typed deserialisation all
    /// work against the real endpoint.
    /// </summary>
    [Test]
    public async Task SendAsync_WithStructuredOutputRequest_ReturnsDeserializedResponse()
    {
        // Arrange
        const string prompt =
            "Return a structured greeting for a person named Ada who is 42 years old. " +
            "Populate all fields: name, age, and a short greeting message.";
        var options = new MessageRequestOptions { MaxTokens = 128 };

        // Act
        var result = await MessageClient.SendAsync<GreetingResponse>(prompt, options);

        // Assert
        Assert.That(result.IsSuccess, Is.True,
            () => $"Expected a successful response but received an error — " +
                  $"Code: {result.Error?.Code}, Message: {result.Error?.Message}");

        Assert.That(result.Response, Is.Not.Null,
            "Expected a deserialised GreetingResponse but got null.");

        Assert.That(result.Response!.Name, Is.Not.Null.And.Not.Empty,
            "Expected the Name field to be populated.");

        Assert.That(result.Response.Age, Is.GreaterThan(0),
            "Expected the Age field to contain a positive value.");

        Assert.That(result.Response.Message, Is.Not.Null.And.Not.Empty,
            "Expected the Message field to contain greeting text.");
    }

    /// <summary>Structured output shape requested in <see cref="SendAsync_WithStructuredOutputRequest_ReturnsDeserializedResponse"/>.</summary>
    private sealed class GreetingResponse
    {
        /// <summary>Gets or sets the name of the person being greeted.</summary>
        public string Name { get; init; } = string.Empty;

        /// <summary>Gets or sets the age of the person being greeted.</summary>
        public int Age { get; init; }

        /// <summary>Gets or sets the greeting text.</summary>
        public string Message { get; init; } = string.Empty;
    }
}
