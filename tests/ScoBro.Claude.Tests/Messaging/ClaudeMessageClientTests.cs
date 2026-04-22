using System.Net;
using NUnit.Framework;
using ScoBro.Claude.Configuration;
using ScoBro.Claude.Messaging;
using ScoBro.Claude.Models;
using ScoBro.Claude.Tests.Infrastructure;

namespace ScoBro.Claude.Tests.Messaging;

[TestFixture]
public class ClaudeMessageClientTests
{
    private MockHttpMessageHandler _handler = null!;
    private ClaudeMessageClient _client = null!;

    [SetUp]
    public void SetUp()
    {
        _handler = new MockHttpMessageHandler();
        _client = ClaudeMessageClientFactory.Create(_handler);
    }

    // ── SendAsync(prompt) ──────────────────────────────────────────────────

    [Test]
    public async Task SendAsync_SuccessfulResponse_ReturnsSuccessResultWithContent()
    {
        // Arrange
        const string responseText = "Hello from Claude!";
        _handler.EnqueueJsonResponse(HttpStatusCode.OK, BuildTextResponse(responseText));

        // Act
        var result = await _client.SendAsync("Hello!");

        // Assert
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Content, Is.EqualTo(responseText));
        Assert.That(result.Error, Is.Null);
    }

    [Test]
    public async Task SendAsync_ApiReturnsUnauthorized_ReturnsFailureResult()
    {
        // Arrange
        const string errorJson = """{"error":{"type":"authentication_error","message":"Invalid API key"}}""";
        _handler.EnqueueJsonResponse(HttpStatusCode.Unauthorized, errorJson);

        // Act
        var result = await _client.SendAsync("Hello!");

        // Assert
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Is.Not.Null);
        Assert.That(result.Error!.Code, Is.EqualTo("authentication_error"));
        Assert.That(result.Error.Source, Is.EqualTo(ClaudeErrorSource.Api));
    }

    [Test]
    public async Task SendAsync_EmptyContentBlocks_ReturnsFailureResult()
    {
        // Arrange
        const string responseJson = """{"type":"message","role":"assistant","content":[],"stop_reason":"end_turn"}""";
        _handler.EnqueueJsonResponse(HttpStatusCode.OK, responseJson);

        // Act
        var result = await _client.SendAsync("Hello!");

        // Assert
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Code, Is.EqualTo("empty_response"));
    }

    [Test]
    public void SendAsync_CancellationRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        Assert.That(
            async () => await _client.SendAsync("Hello!", cancellationToken: cts.Token),
            Throws.InstanceOf<OperationCanceledException>());
    }

    // ── SendAsync(prompt) with per-request options ─────────────────────────

    [Test]
    public async Task SendAsync_WithModelOverride_SendsRequestWithOverriddenModel()
    {
        // Arrange
        _handler.EnqueueJsonResponse(HttpStatusCode.OK, BuildTextResponse("Hi!"));
        var options = new MessageRequestOptions { Model = "claude-opus-4-7" };

        // Act
        await _client.SendAsync("Hello!", options);

        // Assert — verify the body sent to the handler contains the overridden model
        var requestBody = await ReadRequestBodyAsync(_handler.LastRequest!);
        Assert.That(requestBody, Does.Contain("claude-opus-4-7"));
    }

    [Test]
    public async Task SendAsync_WithSystemPromptOverride_SendsRequestWithSystemPrompt()
    {
        // Arrange
        _handler.EnqueueJsonResponse(HttpStatusCode.OK, BuildTextResponse("Hi!"));
        var options = new MessageRequestOptions { SystemPrompt = "You are a poet." };

        // Act
        await _client.SendAsync("Hello!", options);

        // Assert
        var requestBody = await ReadRequestBodyAsync(_handler.LastRequest!);
        Assert.That(requestBody, Does.Contain("You are a poet."));
    }

    [Test]
    public async Task SendAsync_WithMaxTokensOverride_SendsRequestWithMaxTokens()
    {
        // Arrange
        _handler.EnqueueJsonResponse(HttpStatusCode.OK, BuildTextResponse("Hi!"));
        var options = new MessageRequestOptions { MaxTokens = 512 };

        // Act
        await _client.SendAsync("Hello!", options);

        // Assert
        var requestBody = await ReadRequestBodyAsync(_handler.LastRequest!);
        Assert.That(requestBody, Does.Contain("512"));
    }

    [Test]
    public async Task SendAsync_WithTemperatureOverride_SendsRequestWithTemperature()
    {
        // Arrange
        _handler.EnqueueJsonResponse(HttpStatusCode.OK, BuildTextResponse("Hi!"));
        var options = new MessageRequestOptions { Temperature = 0.0 };

        // Act
        await _client.SendAsync("Hello!", options);

        // Assert
        var requestBody = await ReadRequestBodyAsync(_handler.LastRequest!);
        Assert.That(requestBody, Does.Contain("temperature"));
    }

    // ── SendAsync<TResponse> ───────────────────────────────────────────────

    [Test]
    public async Task SendAsync_Typed_SuccessfulToolUseResponse_ReturnsDeserializedObject()
    {
        // Arrange
        var responseJson = BuildToolUseResponse("structured_response", """{"name":"Alice","age":30}""");
        _handler.EnqueueJsonResponse(HttpStatusCode.OK, responseJson);

        // Act
        var result = await _client.SendAsync<PersonResponse>("Give me a person.");

        // Assert
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Response, Is.Not.Null);
        Assert.That(result.Response!.Name, Is.EqualTo("Alice"));
        Assert.That(result.Response.Age, Is.EqualTo(30));
    }

    [Test]
    public async Task SendAsync_Typed_ApiError_ReturnsFailureResultWithoutThrowing()
    {
        // Arrange
        const string errorJson = """{"error":{"type":"overloaded_error","message":"API overloaded"}}""";
        _handler.EnqueueJsonResponse(HttpStatusCode.ServiceUnavailable, errorJson);

        // Act
        var result = await _client.SendAsync<PersonResponse>("Give me a person.");

        // Assert
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Response, Is.Null);
        Assert.That(result.Error!.Source, Is.EqualTo(ClaudeErrorSource.Api));
    }

    [Test]
    public async Task SendAsync_Typed_SendsToolDefinitionInRequestBody()
    {
        // Arrange
        var responseJson = BuildToolUseResponse("structured_response", """{"name":"Bob","age":25}""");
        _handler.EnqueueJsonResponse(HttpStatusCode.OK, responseJson);

        // Act
        await _client.SendAsync<PersonResponse>("Give me a person.");

        // Assert
        var requestBody = await ReadRequestBodyAsync(_handler.LastRequest!);
        Assert.That(requestBody, Does.Contain("structured_response"));
        Assert.That(requestBody, Does.Contain("tool_choice"));
    }

    // ── SendAsync(prompt, jsonSchema) ─────────────────────────────────────

    [Test]
    public async Task SendAsync_RawSchema_SuccessfulResponse_ReturnsJsonString()
    {
        // Arrange
        const string rawSchema = """{"type":"object","properties":{"value":{"type":"string"}}}""";
        var responseJson = BuildToolUseResponse("structured_response", """{"value":"test"}""");
        _handler.EnqueueJsonResponse(HttpStatusCode.OK, responseJson);

        // Act
        var result = await _client.SendAsync("Give me a value.", rawSchema);

        // Assert
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Content, Does.Contain("value"));
    }

    [Test]
    public async Task SendAsync_RawSchema_InvalidJson_ReturnsLibraryFailureWithoutThrowing()
    {
        // Arrange
        const string invalidSchema = "not json at all {{";

        // Act
        var result = await _client.SendAsync("Give me a value.", invalidSchema);

        // Assert
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error!.Source, Is.EqualTo(ClaudeErrorSource.Library));
        Assert.That(result.Error.Code, Is.EqualTo("invalid_schema"));
    }

    // ── SendAsync(prompt, context) ─────────────────────────────────────────

    [Test]
    public async Task SendAsync_MultiTurn_SuccessfulResponse_ReturnsUpdatedContext()
    {
        // Arrange
        _handler.EnqueueJsonResponse(HttpStatusCode.OK, BuildTextResponse("I am Claude."));
        var initialContext = new ConversationContext();

        // Act
        var (result, updatedContext) = await _client.SendAsync("Who are you?", initialContext);

        // Assert
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(updatedContext.Messages, Has.Count.EqualTo(2));
        Assert.That(updatedContext.Messages[0].Role, Is.EqualTo("user"));
        Assert.That(updatedContext.Messages[0].Content, Is.EqualTo("Who are you?"));
        Assert.That(updatedContext.Messages[1].Role, Is.EqualTo("assistant"));
        Assert.That(updatedContext.Messages[1].Content, Is.EqualTo("I am Claude."));
    }

    [Test]
    public async Task SendAsync_MultiTurn_ErrorResponse_ReturnsContextWithOnlyUserMessage()
    {
        // Arrange
        const string errorJson = """{"error":{"type":"server_error","message":"Internal error"}}""";
        _handler.EnqueueJsonResponse(HttpStatusCode.InternalServerError, errorJson);
        var initialContext = new ConversationContext();

        // Act
        var (result, updatedContext) = await _client.SendAsync("Who are you?", initialContext);

        // Assert
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(updatedContext.Messages, Has.Count.EqualTo(1));
        Assert.That(updatedContext.Messages[0].Role, Is.EqualTo("user"));
    }

    [Test]
    public async Task SendAsync_MultiTurn_SendsPriorTurnsInRequestBody()
    {
        // Arrange
        _handler.EnqueueJsonResponse(HttpStatusCode.OK, BuildTextResponse("Answer."));
        var context = new ConversationContext()
            .WithUserMessage("First question")
            .WithAssistantMessage("First answer");

        // Act
        await _client.SendAsync("Second question", context);

        // Assert
        var requestBody = await ReadRequestBodyAsync(_handler.LastRequest!);
        Assert.That(requestBody, Does.Contain("First question"));
        Assert.That(requestBody, Does.Contain("First answer"));
        Assert.That(requestBody, Does.Contain("Second question"));
    }

    // ── StreamAsync ────────────────────────────────────────────────────────

    [Test]
    public async Task StreamAsync_SuccessfulStream_YieldsTextDeltasAndMessageComplete()
    {
        // Arrange
        var sseBody = BuildSseStream(
            ("content_block_delta", """{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Hello"}}"""),
            ("content_block_delta", """{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":" world"}}"""),
            ("message_delta", """{"delta":{"stop_reason":"end_turn"}}"""),
            ("message_stop", """{}"""));

        _handler.EnqueueResponse(HttpStatusCode.OK, sseBody, "text/event-stream");

        // Act
        var events = new List<ClaudeStreamEvent>();
        await foreach (var evt in _client.StreamAsync("Hello!"))
            events.Add(evt);

        // Assert
        var textDeltas = events.OfType<TextDeltaEvent>().ToList();
        var completeEvent = events.OfType<MessageCompleteEvent>().SingleOrDefault();

        Assert.That(textDeltas, Has.Count.EqualTo(2));
        Assert.That(textDeltas[0].Delta, Is.EqualTo("Hello"));
        Assert.That(textDeltas[1].Delta, Is.EqualTo(" world"));
        Assert.That(completeEvent, Is.Not.Null);
        Assert.That(completeEvent!.FullContent, Is.EqualTo("Hello world"));
        Assert.That(completeEvent.StopReason, Is.EqualTo("end_turn"));
    }

    [Test]
    public async Task StreamAsync_ApiError_YieldsErrorEvent()
    {
        // Arrange
        const string errorJson = """{"error":{"type":"overloaded_error","message":"Service unavailable"}}""";
        _handler.EnqueueJsonResponse(HttpStatusCode.ServiceUnavailable, errorJson);

        // Act
        var events = new List<ClaudeStreamEvent>();
        await foreach (var evt in _client.StreamAsync("Hello!"))
            events.Add(evt);

        // Assert
        var errorEvent = events.OfType<ErrorEvent>().SingleOrDefault();
        Assert.That(errorEvent, Is.Not.Null);
        Assert.That(errorEvent!.Error.Source, Is.EqualTo(ClaudeErrorSource.Api));
    }

    // ── Helpers ────────────────────────────────────────────────────────────

    private static string BuildTextResponse(string text)
        => $$"""
             {
               "type": "message",
               "role": "assistant",
               "content": [{"type": "text", "text": "{{text}}"}],
               "stop_reason": "end_turn"
             }
             """;

    private static string BuildToolUseResponse(string toolName, string inputJson)
        => $$"""
             {
               "type": "message",
               "role": "assistant",
               "content": [{"type": "tool_use", "name": "{{toolName}}", "input": {{inputJson}}}],
               "stop_reason": "tool_use"
             }
             """;

    private static string BuildSseStream(params (string EventType, string Data)[] events)
    {
        var builder = new System.Text.StringBuilder();
        foreach (var (eventType, data) in events)
        {
            builder.AppendLine($"event: {eventType}");
            builder.AppendLine($"data: {data}");
            builder.AppendLine();
        }

        return builder.ToString();
    }

    private static async Task<string> ReadRequestBodyAsync(HttpRequestMessage request)
    {
        if (request.Content is null)
            return string.Empty;

        return await request.Content.ReadAsStringAsync();
    }

    // ── Test data types ────────────────────────────────────────────────────

    private sealed class PersonResponse
    {
        public string Name { get; init; } = string.Empty;
        public int Age { get; init; }
    }
}
