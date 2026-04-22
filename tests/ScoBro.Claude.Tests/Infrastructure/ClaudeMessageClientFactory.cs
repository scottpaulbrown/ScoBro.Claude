using Microsoft.Extensions.Logging.Abstractions;
using ScoBro.Claude.Configuration;
using ScoBro.Claude.Messaging;

namespace ScoBro.Claude.Tests.Infrastructure;

/// <summary>
/// Creates <see cref="ClaudeMessageClient"/> instances wired to a <see cref="MockHttpMessageHandler"/>
/// so unit tests can exercise the client without making real network calls.
/// </summary>
internal static class ClaudeMessageClientFactory
{
    /// <summary>
    /// Builds a <see cref="ClaudeMessageClient"/> backed by <paramref name="handler"/> with
    /// default options unless <paramref name="options"/> is supplied.
    /// </summary>
    /// <param name="handler">The mock handler that intercepts all outbound HTTP requests.</param>
    /// <param name="options">
    /// Client-level defaults. When <see langword="null"/>, a minimal default configuration is used.
    /// </param>
    /// <returns>A <see cref="ClaudeMessageClient"/> ready for testing.</returns>
    public static ClaudeMessageClient Create(
        MockHttpMessageHandler handler,
        ClaudeMessageClientOptions? options = null)
    {
        var httpClient = new HttpClient(handler);
        var clientOptions = options ?? new ClaudeMessageClientOptions { Model = "claude-test-model" };
        var logger = NullLogger<ClaudeMessageClient>.Instance;
        return new ClaudeMessageClient(httpClient, clientOptions, logger);
    }
}
