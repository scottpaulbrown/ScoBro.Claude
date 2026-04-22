using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ScoBro.Claude.Configuration;
using ScoBro.Claude.Messaging;

namespace ScoBro.Claude.Extensions;

/// <summary>
/// Extension methods for registering ScoBro.Claude services with an <see cref="IServiceCollection"/>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IClaudeMessageClient"/> and all required services, binding options
    /// from the <c>ScoBroClaude</c> section of <paramref name="configuration"/>.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <param name="configuration">
    /// The application configuration root or section. Options are read from the
    /// <see cref="ScoBroClaudeOptions.SectionName"/> key.
    /// </param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="services"/> or <paramref name="configuration"/> is <see langword="null"/>.
    /// </exception>
    public static IServiceCollection AddScoBroClaude(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.Configure<ScoBroClaudeOptions>(
            configuration.GetSection(ScoBroClaudeOptions.SectionName));

        return RegisterMessageClient(services);
    }

    /// <summary>
    /// Registers <see cref="IClaudeMessageClient"/> and all required services, configuring
    /// options via the provided delegate rather than <c>IConfiguration</c>.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <param name="configure">A delegate that populates a <see cref="ScoBroClaudeOptions"/> instance.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="services"/> or <paramref name="configure"/> is <see langword="null"/>.
    /// </exception>
    public static IServiceCollection AddScoBroClaude(
        this IServiceCollection services,
        Action<ScoBroClaudeOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure);

        return RegisterMessageClient(services);
    }

    private static IServiceCollection RegisterMessageClient(IServiceCollection services)
    {
        services.AddTransient(serviceProvider =>
            serviceProvider
                .GetRequiredService<IOptions<ScoBroClaudeOptions>>()
                .Value
                .MessageClient);

        services.AddHttpClient<IClaudeMessageClient, ClaudeMessageClient>(
            (serviceProvider, client) =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<ScoBroClaudeOptions>>()
                    .Value;

                ValidateOptions(options);

                client.DefaultRequestHeaders.Add("x-api-key", options.ApiKey);
                client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
            });

        return services;
    }

    private static void ValidateOptions(ScoBroClaudeOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ApiKey))
            throw new InvalidOperationException(
                $"ScoBro.Claude: '{nameof(ScoBroClaudeOptions.ApiKey)}' must be set. " +
                $"Configure it under the '{ScoBroClaudeOptions.SectionName}' section in appsettings.json " +
                $"or via the configure delegate.");
    }
}
