namespace ScoBro.Claude.Models;

/// <summary>
/// Represents the outcome of a Messages API request, carrying either the text content on
/// success or a <see cref="ClaudeError"/> on failure. The library never throws for expected
/// API or network failures — callers inspect <see cref="IsSuccess"/> to branch.
/// </summary>
public class ClaudeResult
{
    /// <summary>
    /// Initializes a new <see cref="ClaudeResult"/>.
    /// </summary>
    /// <param name="content">The raw text content returned by the model, or <see langword="null"/> on failure.</param>
    /// <param name="error">The error detail, or <see langword="null"/> on success.</param>
    protected ClaudeResult(string? content, ClaudeError? error)
    {
        Content = content;
        Error = error;
    }

    /// <summary>Gets a value indicating whether the operation succeeded.</summary>
    public bool IsSuccess => Error is null;

    /// <summary>
    /// Gets the raw text content returned by the model. <see langword="null"/> when <see cref="IsSuccess"/> is <see langword="false"/>.
    /// </summary>
    public string? Content { get; }

    /// <summary>
    /// Gets the error detail when the operation failed. <see langword="null"/> when <see cref="IsSuccess"/> is <see langword="true"/>.
    /// </summary>
    public ClaudeError? Error { get; }

    /// <summary>Creates a successful <see cref="ClaudeResult"/> with the given text content.</summary>
    /// <param name="content">The text response from the model.</param>
    /// <returns>A successful result.</returns>
    public static ClaudeResult Success(string content) => new(content, null);

    /// <summary>Creates a failed <see cref="ClaudeResult"/> with the given error.</summary>
    /// <param name="error">The error that caused the operation to fail.</param>
    /// <returns>A failed result.</returns>
    public static ClaudeResult Failure(ClaudeError error) => new(null, error);

    /// <summary>
    /// Creates a successful <see cref="ClaudeResult{TResponse}"/> with the given content and deserialized response.
    /// </summary>
    /// <typeparam name="TResponse">The type of the structured response payload.</typeparam>
    /// <param name="content">The raw text content from the model.</param>
    /// <param name="response">The deserialized structured response.</param>
    /// <returns>A successful typed result.</returns>
    public static ClaudeResult<TResponse> Success<TResponse>(string content, TResponse response)
        where TResponse : class
        => ClaudeResult<TResponse>.SuccessWithResponse(content, response);

    /// <summary>
    /// Creates a failed <see cref="ClaudeResult{TResponse}"/> with the given error.
    /// </summary>
    /// <typeparam name="TResponse">The type of the structured response payload.</typeparam>
    /// <param name="error">The error that caused the operation to fail.</param>
    /// <returns>A failed typed result.</returns>
    public static ClaudeResult<TResponse> Failure<TResponse>(ClaudeError error)
        where TResponse : class
        => ClaudeResult<TResponse>.FailureWithError(error);
}

/// <summary>
/// Represents the outcome of a structured-output Messages API request. On success, <see cref="Response"/>
/// holds the model output deserialized into <typeparamref name="TResponse"/>.
/// </summary>
/// <typeparam name="TResponse">The C# type into which the model's JSON output is deserialized.</typeparam>
public sealed class ClaudeResult<TResponse> : ClaudeResult
    where TResponse : class
{
    private ClaudeResult(string? content, ClaudeError? error, TResponse? response)
        : base(content, error)
    {
        Response = response;
    }

    /// <summary>
    /// Gets the deserialized structured response. <see langword="null"/> when <see cref="ClaudeResult.IsSuccess"/> is <see langword="false"/>.
    /// </summary>
    public TResponse? Response { get; }

    internal static ClaudeResult<TResponse> SuccessWithResponse(string content, TResponse response)
        => new(content, null, response);

    internal static ClaudeResult<TResponse> FailureWithError(ClaudeError error)
        => new(null, error, default);
}
