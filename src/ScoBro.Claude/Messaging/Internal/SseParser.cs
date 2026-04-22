using System.Runtime.CompilerServices;
using System.Text;

namespace ScoBro.Claude.Messaging.Internal;

/// <summary>
/// Reads a Server-Sent Events stream and yields each complete event as a <see cref="SseEvent"/>.
/// The parser accumulates lines into events using the SSE specification's blank-line dispatch rule.
/// </summary>
internal static class SseParser
{
    /// <summary>
    /// Asynchronously enumerates <see cref="SseEvent"/> instances parsed from <paramref name="stream"/>.
    /// </summary>
    /// <param name="stream">The response content stream carrying SSE data.</param>
    /// <param name="cancellationToken">Token used to stop enumeration early.</param>
    /// <returns>An async sequence of parsed SSE events.</returns>
    public static async IAsyncEnumerable<SseEvent> ParseAsync(
        Stream stream,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);

        string? currentEventType = null;
        var dataLines = new List<string>();

        while (true)
        {
            var line = await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
            if (line is null)
                break;

            if (line.StartsWith("event:", StringComparison.Ordinal))
            {
                currentEventType = line["event:".Length..].Trim();
            }
            else if (line.StartsWith("data:", StringComparison.Ordinal))
            {
                dataLines.Add(line["data:".Length..].TrimStart());
            }
            else if (line.Length == 0 && currentEventType is not null && dataLines.Count > 0)
            {
                yield return new SseEvent(currentEventType, string.Join('\n', dataLines));
                currentEventType = null;
                dataLines.Clear();
            }
        }
    }
}

/// <summary>A single dispatched Server-Sent Event carrying a type and its data payload.</summary>
/// <param name="EventType">The value of the SSE <c>event:</c> field.</param>
/// <param name="Data">The concatenated value of all <c>data:</c> lines for this event.</param>
internal sealed record SseEvent(string EventType, string Data);
