using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using ScoBro.Claude.Configuration;
using ScoBro.Claude.Extensions;
using ScoBro.Claude.Messaging;

namespace ScoBro.Claude.IntegrationTests.Infrastructure;

/// <summary>
/// Base class for all integration tests. Resolves the Anthropic API key from the environment
/// or user secrets, wires up the DI container via <see cref="ServiceCollectionExtensions.AddScoBroClaude"/>,
/// and exposes a fully configured <see cref="IClaudeMessageClient"/> to each test.
/// Tests are skipped (rather than failed) when the API key is absent, so that standard CI
/// pipelines without credentials do not report spurious failures.
/// </summary>
[TestFixture]
public abstract class IntegrationTestBase
{
    /// <summary>
    /// The environment variable consulted first when resolving the API key.
    /// Set this in authorised CI pipelines via a secret variable.
    /// </summary>
    public const string ApiKeyEnvironmentVariable = "SCOBRO_CLAUDE_APIKEY";

    /// <summary>Gets the configured <see cref="IClaudeMessageClient"/> for use in tests.</summary>
    protected IClaudeMessageClient MessageClient { get; private set; } = null!;

    private ServiceProvider? _serviceProvider;

    /// <summary>
    /// Resolves the API key, builds the DI container, and resolves <see cref="IClaudeMessageClient"/>.
    /// Calls <see cref="Assert.Ignore"/> when no API key is available so the test is skipped
    /// with an actionable message rather than producing an unauthenticated request.
    /// </summary>
    [SetUp]
    public void SetUpIntegration()
    {
        var apiKey = ResolveApiKey();

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Assert.Ignore(
                $"Integration test skipped: no API key found. " +
                $"Supply it via the '{ApiKeyEnvironmentVariable}' environment variable " +
                $"or via user secrets under the key '{ScoBroClaudeOptions.SectionName}:ApiKey'. " +
                $"See tests/ScoBro.Claude.IntegrationTests/INTEGRATION_TESTS.md for details.");
        }

        var services = new ServiceCollection();
        services.AddScoBroClaude(options => options.ApiKey = apiKey);

        _serviceProvider = services.BuildServiceProvider();
        MessageClient = _serviceProvider.GetRequiredService<IClaudeMessageClient>();
    }

    /// <summary>Disposes the DI container after each test.</summary>
    [TearDown]
    public async Task TearDownIntegration()
    {
        if (_serviceProvider is not null)
            await _serviceProvider.DisposeAsync();
    }

    /// <summary>
    /// Checks the <see cref="ApiKeyEnvironmentVariable"/> environment variable first, then
    /// falls back to user secrets (key: <c>ScoBroClaude:ApiKey</c>).
    /// </summary>
    /// <returns>The API key, or <see langword="null"/> / empty when not configured.</returns>
    private static string? ResolveApiKey()
    {
        var fromEnvironment = Environment.GetEnvironmentVariable(ApiKeyEnvironmentVariable);
        if (!string.IsNullOrWhiteSpace(fromEnvironment))
            return fromEnvironment;

        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<IntegrationTestBase>()
            .Build();

        return configuration[$"{ScoBroClaudeOptions.SectionName}:ApiKey"];
    }
}
