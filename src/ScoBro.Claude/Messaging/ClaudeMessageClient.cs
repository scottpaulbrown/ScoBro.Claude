using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using ScoBro.Claude.Configuration;
using ScoBro.Claude.Messaging.Internal;
using ScoBro.Claude.Models;

namespace ScoBro.Claude.Messaging;

/// <summary>
/// Sends requests to the Anthropic Messages API using <see cref="HttpClient"/>. Supports
/// single-turn, multi-turn, structured-output, streaming, and cancellable request modes.
/// API and network errors are returned as <see cref="ClaudeResult"/> failures rather than thrown.
/// </summary>
public sealed class ClaudeMessageClient : IClaudeMessageClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private const string MessagesEndpoint = "https://api.anthropic.com/v1/messages";
    private const string AnthropicVersion = "2023-06-01";
    private const string StructuredToolName = "structured_response";
    private const int DefaultMaxTokens = 1024;

    private readonly HttpClient _httpClient;
    private readonly ClaudeMessageClientOptions _clientOptions;
    private readonly ILogger<ClaudeMessageClient> _logger;

    /// <summary>
    /// Initializes a new <see cref="ClaudeMessageClient"/>.
    /// </summary>
    /// <param name="httpClient">
    /// The <see cref="HttpClient"/> to use. Should have the Anthropic API key and version headers
    /// pre-configured (typically done by the DI registration helper).
    /// </param>
    /// <param name="clientOptions">Default model, system prompt, and tuning parameter values.</param>
    /// <param name="logger">Logger for request lifecycle diagnostics.</param>
    public ClaudeMessageClient(
        HttpClient httpClient,
        ClaudeMessageClientOptions clientOptions,
        ILogger<ClaudeMessageClient> logger)
    {
        _httpClient = httpClient;
        _clientOptions = clientOptions;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<ClaudeResult> SendAsync(
        string prompt,
        MessageRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Sending stateless single-turn request.");

        var request = BuildRequest(
            messages: [new AnthropicMessage { Role = "user", Content = prompt }],
            options: options,
            stream: false);

        return await PostAndExtractTextAsync(request, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<ClaudeResult<TResponse>> SendAsync<TResponse>(
        string prompt,
        MessageRequestOptions? options = null,
        CancellationToken cancellationToken = default)
        where TResponse : class
    {
        _logger.LogDebug("Sending structured-output request for type {Type}.", typeof(TResponse).Name);

        var schema = JsonSchemaDeriver.Derive<TResponse>();
        return await SendWithSchemaAsync<TResponse>(prompt, schema, options, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<ClaudeResult> SendAsync(
        string prompt,
        string jsonSchema,
        MessageRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Sending structured-output request with raw JSON schema.");

        JsonNode schemaNode;
        try
        {
            schemaNode = JsonSchemaDeriver.ParseRawSchema(jsonSchema);
        }
        catch (JsonException ex)
        {
            var parseError = new ClaudeError("invalid_schema", ex.Message, ClaudeErrorSource.Library);
            return ClaudeResult.Failure(parseError);
        }

        var request = BuildStructuredRequest(
            messages: [new AnthropicMessage { Role = "user", Content = prompt }],
            schema: schemaNode,
            options: options,
            stream: false);

        var (rawJson, error) = await PostAndExtractToolInputAsync(request, cancellationToken)
            .ConfigureAwait(false);

        if (error is not null)
            return ClaudeResult.Failure(error);

        return ClaudeResult.Success(rawJson!);
    }

    /// <inheritdoc />
    public async Task<(ClaudeResult Result, ConversationContext UpdatedContext)> SendAsync(
        string prompt,
        ConversationContext context,
        MessageRequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Sending multi-turn request with {TurnCount} prior turns.", context.Messages.Count / 2);

        var contextWithPrompt = context.WithUserMessage(prompt);
        var messages = contextWithPrompt.Messages
            .Select(m => new AnthropicMessage { Role = m.Role, Content = m.Content })
            .ToList();

        var request = BuildRequest(messages, options, stream: false);
        var result = await PostAndExtractTextAsync(request, cancellationToken).ConfigureAwait(false);

        var updatedContext = result.IsSuccess
            ? contextWithPrompt.WithAssistantMessage(result.Content!)
            : contextWithPrompt;

        return (result, updatedContext);
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<ClaudeStreamEvent> StreamAsync(
        string prompt,
        MessageRequestOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Starting streaming request.");

        var request = BuildRequest(
            messages: [new AnthropicMessage { Role = "user", Content = prompt }],
            options: options,
            stream: true);

        var (response, networkError) = await TryPostStreamingAsync(request, cancellationToken)
            .ConfigureAwait(false);

        if (networkError is not null)
        {
            yield return new ErrorEvent(networkError);
            yield break;
        }

        if (!response!.IsSuccessStatusCode)
        {
            var apiError = await ReadApiErrorAsync(response, cancellationToken).ConfigureAwait(false);
            _logger.LogError("Streaming request failed with status {Status}.", response.StatusCode);
            response.Dispose();
            yield return new ErrorEvent(apiError);
            yield break;
        }

        var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        var contentBuilder = new System.Text.StringBuilder();
        string stopReason = "end_turn";

        await foreach (var sseEvent in SseParser.ParseAsync(stream, cancellationToken).ConfigureAwait(false))
        {
            if (sseEvent.EventType == "content_block_delta")
            {
                var delta = JsonSerializer.Deserialize<AnthropicStreamDelta>(sseEvent.Data, JsonOptions);
                var text = delta?.Delta?.Text;
                if (!string.IsNullOrEmpty(text))
                {
                    contentBuilder.Append(text);
                    yield return new TextDeltaEvent(text);
                }
            }
            else if (sseEvent.EventType == "message_delta")
            {
                var messageDelta = JsonSerializer.Deserialize<AnthropicMessageDelta>(sseEvent.Data, JsonOptions);
                stopReason = messageDelta?.Delta?.StopReason ?? stopReason;
            }
            else if (sseEvent.EventType == "message_stop")
            {
                yield return new MessageCompleteEvent(contentBuilder.ToString(), stopReason);
            }
            else if (sseEvent.EventType == "error")
            {
                var errorResponse = JsonSerializer.Deserialize<AnthropicErrorResponse>(sseEvent.Data, JsonOptions);
                var streamError = ParseApiError(errorResponse?.Error);
                _logger.LogError("Stream error event received: {Message}", streamError.Message);
                yield return new ErrorEvent(streamError);
                yield break;
            }
        }

        response.Dispose();
    }

    private async Task<(HttpResponseMessage? Response, ClaudeError? Error)> TryPostStreamingAsync(
        AnthropicMessageRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await PostStreamingAsync(request, cancellationToken).ConfigureAwait(false);
            return (response, null);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Network error during streaming request.");
            return (null, new ClaudeError("network_error", ex.Message, ClaudeErrorSource.Library));
        }
    }

    private async Task<ClaudeResult<TResponse>> SendWithSchemaAsync<TResponse>(
        string prompt,
        JsonNode schema,
        MessageRequestOptions? options,
        CancellationToken cancellationToken)
        where TResponse : class
    {
        var request = BuildStructuredRequest(
            messages: [new AnthropicMessage { Role = "user", Content = prompt }],
            schema: schema,
            options: options,
            stream: false);

        var (rawJson, error) = await PostAndExtractToolInputAsync(request, cancellationToken)
            .ConfigureAwait(false);

        if (error is not null)
            return ClaudeResult.Failure<TResponse>(error);

        try
        {
            var deserialized = JsonSerializer.Deserialize<TResponse>(rawJson!, JsonOptions);
            if (deserialized is null)
            {
                var nullError = new ClaudeError("null_response", "Deserialized response was null.", ClaudeErrorSource.Library);
                return ClaudeResult.Failure<TResponse>(nullError);
            }

            return ClaudeResult.Success(rawJson!, deserialized);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize structured response into {Type}.", typeof(TResponse).Name);
            var deserializationError = new ClaudeError("deserialization_error", ex.Message, ClaudeErrorSource.Library);
            return ClaudeResult.Failure<TResponse>(deserializationError);
        }
    }

    private async Task<ClaudeResult> PostAndExtractTextAsync(
        AnthropicMessageRequest request,
        CancellationToken cancellationToken)
    {
        AnthropicMessageResponse? response;
        try
        {
            using var httpResponse = await PostAsync(request, cancellationToken).ConfigureAwait(false);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var apiError = await ReadApiErrorAsync(httpResponse, cancellationToken).ConfigureAwait(false);
                _logger.LogError("API request failed with status {Status}: {Message}", httpResponse.StatusCode, apiError.Message);
                return ClaudeResult.Failure(apiError);
            }

            response = await httpResponse.Content
                .ReadFromJsonAsync<AnthropicMessageResponse>(JsonOptions, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Network or deserialization error during request.");
            return ClaudeResult.Failure(new ClaudeError("network_error", ex.Message, ClaudeErrorSource.Library));
        }

        var text = response?.Content?
            .Where(b => b.Type == "text")
            .Select(b => b.Text)
            .FirstOrDefault(t => t is not null);

        if (text is null)
        {
            return ClaudeResult.Failure(new ClaudeError("empty_response", "The API returned no text content.", ClaudeErrorSource.Api));
        }

        _logger.LogDebug("Request completed successfully.");
        return ClaudeResult.Success(text);
    }

    private async Task<(string? RawJson, ClaudeError? Error)> PostAndExtractToolInputAsync(
        AnthropicMessageRequest request,
        CancellationToken cancellationToken)
    {
        AnthropicMessageResponse? response;
        try
        {
            using var httpResponse = await PostAsync(request, cancellationToken).ConfigureAwait(false);

            if (!httpResponse.IsSuccessStatusCode)
            {
                var apiError = await ReadApiErrorAsync(httpResponse, cancellationToken).ConfigureAwait(false);
                _logger.LogError("Structured API request failed with status {Status}.", httpResponse.StatusCode);
                return (null, apiError);
            }

            response = await httpResponse.Content
                .ReadFromJsonAsync<AnthropicMessageResponse>(JsonOptions, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Network or deserialization error during structured request.");
            return (null, new ClaudeError("network_error", ex.Message, ClaudeErrorSource.Library));
        }

        var toolInput = response?.Content?
            .FirstOrDefault(b => b.Type == "tool_use" && b.Name == StructuredToolName)
            ?.Input;

        if (toolInput is null)
        {
            return (null, new ClaudeError("empty_response", "The API returned no tool_use content block.", ClaudeErrorSource.Api));
        }

        return (toolInput.ToJsonString(), null);
    }

    private async Task<HttpResponseMessage> PostAsync(
        AnthropicMessageRequest request,
        CancellationToken cancellationToken)
    {
        var httpRequest = new HttpRequestMessage(HttpMethod.Post, MessagesEndpoint)
        {
            Content = JsonContent.Create(request, options: JsonOptions)
        };

        return await _httpClient.SendAsync(httpRequest, cancellationToken).ConfigureAwait(false);
    }

    private async Task<HttpResponseMessage> PostStreamingAsync(
        AnthropicMessageRequest request,
        CancellationToken cancellationToken)
    {
        var httpRequest = new HttpRequestMessage(HttpMethod.Post, MessagesEndpoint)
        {
            Content = JsonContent.Create(request, options: JsonOptions)
        };

        return await _httpClient.SendAsync(
            httpRequest,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken).ConfigureAwait(false);
    }

    private AnthropicMessageRequest BuildRequest(
        IReadOnlyList<AnthropicMessage> messages,
        MessageRequestOptions? options,
        bool stream)
        => new()
        {
            Model = options?.Model ?? _clientOptions.Model,
            MaxTokens = options?.MaxTokens ?? _clientOptions.MaxTokens ?? DefaultMaxTokens,
            Messages = messages,
            System = options?.SystemPrompt ?? _clientOptions.SystemPrompt,
            Temperature = options?.Temperature ?? _clientOptions.Temperature,
            Stream = stream
        };

    private AnthropicMessageRequest BuildStructuredRequest(
        IReadOnlyList<AnthropicMessage> messages,
        JsonNode schema,
        MessageRequestOptions? options,
        bool stream)
        => new()
        {
            Model = options?.Model ?? _clientOptions.Model,
            MaxTokens = options?.MaxTokens ?? _clientOptions.MaxTokens ?? DefaultMaxTokens,
            Messages = messages,
            System = options?.SystemPrompt ?? _clientOptions.SystemPrompt,
            Temperature = options?.Temperature ?? _clientOptions.Temperature,
            Stream = stream,
            Tools =
            [
                new AnthropicTool
                {
                    Name = StructuredToolName,
                    Description = "Return a structured response matching the provided schema.",
                    InputSchema = schema
                }
            ],
            ToolChoice = new AnthropicToolChoice { Type = "tool", Name = StructuredToolName }
        };

    private static async Task<ClaudeError> ReadApiErrorAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            var errorResponse = await response.Content
                .ReadFromJsonAsync<AnthropicErrorResponse>(JsonOptions, cancellationToken)
                .ConfigureAwait(false);

            return ParseApiError(errorResponse?.Error);
        }
        catch
        {
            return new ClaudeError(
                ((int)response.StatusCode).ToString(),
                $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}",
                ClaudeErrorSource.Api);
        }
    }

    private static ClaudeError ParseApiError(AnthropicApiError? apiError)
        => new(
            apiError?.Type ?? "unknown_error",
            apiError?.Message ?? "An unknown error occurred.",
            ClaudeErrorSource.Api);
}
