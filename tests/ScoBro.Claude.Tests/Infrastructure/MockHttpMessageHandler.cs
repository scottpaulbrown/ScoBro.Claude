using System.Net;
using System.Text;

namespace ScoBro.Claude.Tests.Infrastructure;

/// <summary>
/// A configurable <see cref="HttpMessageHandler"/> for use in unit tests. Callers set up one or
/// more responses in order; the handler returns them sequentially without making any real network calls.
/// </summary>
internal sealed class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly Queue<HttpResponseMessage> _responseQueue = new();
    private HttpRequestMessage? _lastRequest;

    /// <summary>Gets the most recent <see cref="HttpRequestMessage"/> sent through this handler.</summary>
    public HttpRequestMessage? LastRequest => _lastRequest;

    /// <summary>
    /// Enqueues a response with the given status code and JSON body. Responses are returned in
    /// the order they are enqueued.
    /// </summary>
    /// <param name="statusCode">The HTTP status code for the response.</param>
    /// <param name="jsonBody">The JSON string to use as the response body.</param>
    public void EnqueueJsonResponse(HttpStatusCode statusCode, string jsonBody)
    {
        _responseQueue.Enqueue(new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
        });
    }

    /// <summary>
    /// Enqueues a response with the given status code and plain-text body.
    /// </summary>
    /// <param name="statusCode">The HTTP status code for the response.</param>
    /// <param name="body">The plain-text body for the response.</param>
    /// <param name="contentType">The MIME type for the content.</param>
    public void EnqueueResponse(HttpStatusCode statusCode, string body, string contentType = "text/plain")
    {
        _responseQueue.Enqueue(new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(body, Encoding.UTF8, contentType)
        });
    }

    /// <inheritdoc />
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        _lastRequest = request;

        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled<HttpResponseMessage>(cancellationToken);

        if (_responseQueue.TryDequeue(out var response))
            return Task.FromResult(response);

        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent("No response configured.", Encoding.UTF8, "text/plain")
        });
    }
}
