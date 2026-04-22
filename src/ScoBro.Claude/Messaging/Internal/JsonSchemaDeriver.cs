using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using System.Text.Json.Serialization.Metadata;

namespace ScoBro.Claude.Messaging.Internal;

/// <summary>
/// Derives a JSON Schema <see cref="JsonNode"/> from a C# type using <see cref="JsonSchemaExporter"/>.
/// The resulting schema is suitable for use as the <c>input_schema</c> of an Anthropic tool definition.
/// </summary>
internal static class JsonSchemaDeriver
{
    private static readonly JsonSerializerOptions SerializerOptions = BuildSerializerOptions();

    /// <summary>
    /// Exporter options that treat non-annotated reference types as non-nullable, preventing
    /// <see cref="JsonSchemaExporter"/> from emitting <c>"type":["object","null"]</c> at the root.
    /// Anthropic requires <c>input_schema.type</c> to be the string <c>"object"</c>, not an array.
    /// </summary>
    private static readonly JsonSchemaExporterOptions ExporterOptions = new()
    {
        TreatNullObliviousAsNonNullable = true
    };

    /// <summary>
    /// Returns a JSON Schema node describing the structure of <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The C# type for which to derive the schema.</typeparam>
    /// <returns>A <see cref="JsonNode"/> representing the JSON Schema for <typeparamref name="T"/>.</returns>
    public static JsonNode Derive<T>() => Derive(typeof(T));

    /// <summary>
    /// Returns a JSON Schema node describing the structure of <paramref name="type"/>.
    /// </summary>
    /// <param name="type">The C# type for which to derive the schema.</param>
    /// <returns>A <see cref="JsonNode"/> representing the JSON Schema for <paramref name="type"/>.</returns>
    public static JsonNode Derive(Type type)
        => JsonSchemaExporter.GetJsonSchemaAsNode(SerializerOptions, type, ExporterOptions);

    /// <summary>
    /// Parses a raw JSON schema string into a <see cref="JsonNode"/> for use as an <c>input_schema</c>.
    /// </summary>
    /// <param name="jsonSchema">A valid JSON Schema string.</param>
    /// <returns>A <see cref="JsonNode"/> parsed from the provided schema string.</returns>
    /// <exception cref="JsonException">Thrown when <paramref name="jsonSchema"/> is not valid JSON.</exception>
    public static JsonNode ParseRawSchema(string jsonSchema)
        => JsonNode.Parse(jsonSchema)
           ?? throw new JsonException("The provided JSON schema parsed to a null node.");

    private static JsonSerializerOptions BuildSerializerOptions()
    {
        var options = new JsonSerializerOptions
        {
            TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        options.MakeReadOnly();
        return options;
    }
}
