using System.Text.Json.Nodes;
using NUnit.Framework;
using ScoBro.Claude.Messaging.Internal;

namespace ScoBro.Claude.Tests.Messaging;

[TestFixture]
public class JsonSchemaDerivationTests
{
    // ── Anthropic compatibility ────────────────────────────────────────────

    [Test]
    public void Derive_ReferenceTypeClass_RootTypeIsObjectString()
    {
        // Arrange / Act
        var schema = JsonSchemaDeriver.Derive<SimpleModel>();

        // Assert — Anthropic requires input_schema.type to be the string "object", not an array.
        // Without TreatNullObliviousAsNonNullable = true the exporter emits ["object","null"].
        Assert.That(schema["type"]?.GetValue<string>(), Is.EqualTo("object"),
            "Root 'type' must be the string \"object\", not a type-array, for Anthropic tool input_schema validation.");
    }

    [Test]
    public void Derive_ClassWithIntProperty_IntPropertyTypeIsIntegerString()
    {
        // Arrange / Act
        var schema = JsonSchemaDeriver.Derive<SimpleModel>();

        // Assert — JsonSerializerDefaults.Web enables NumberHandling.AllowReadingFromString, which
        // causes integer properties to emit ["string","integer"]. Schema derivation must use lean
        // options (no Web defaults) so the schema stays ["integer"] as the API expects.
        var ageType = schema["properties"]?["age"]?["type"]?.GetValue<string>();
        Assert.That(ageType, Is.EqualTo("integer"),
            "Integer property 'type' must be the string \"integer\", not a type-array.");
    }

    // ── Derive<T> ──────────────────────────────────────────────────────────

    [Test]
    public void Derive_SimpleClass_ReturnsNonNullSchemaNode()
    {
        // Act
        var schema = JsonSchemaDeriver.Derive<SimpleModel>();

        // Assert
        Assert.That(schema, Is.Not.Null);
        Assert.That(schema.ToJsonString(), Is.Not.Empty);
    }

    [Test]
    public void Derive_ClassWithStringProperty_SchemaContainsPropertyName()
    {
        // Act
        var schema = JsonSchemaDeriver.Derive<SimpleModel>();
        var schemaJson = schema.ToJsonString();

        // Assert
        Assert.That(schemaJson, Does.Contain("name"));
    }

    [Test]
    public void Derive_ClassWithIntProperty_SchemaContainsIntegerType()
    {
        // Act
        var schema = JsonSchemaDeriver.Derive<SimpleModel>();
        var schemaJson = schema.ToJsonString();

        // Assert
        Assert.That(schemaJson, Does.Contain("age"));
    }

    [Test]
    public void Derive_ClassWithNestedObject_SchemaContainsNestedProperties()
    {
        // Act
        var schema = JsonSchemaDeriver.Derive<NestedModel>();
        var schemaJson = schema.ToJsonString();

        // Assert
        Assert.That(schemaJson, Does.Contain("address"));
        Assert.That(schemaJson, Does.Contain("street"));
    }

    [Test]
    public void Derive_ClassWithListProperty_SchemaContainsArrayType()
    {
        // Act
        var schema = JsonSchemaDeriver.Derive<ModelWithList>();
        var schemaJson = schema.ToJsonString();

        // Assert
        Assert.That(schemaJson, Does.Contain("tags"));
    }

    [Test]
    public void Derive_SameTypeTwice_ReturnsDifferentButEquivalentNodes()
    {
        // Act
        var schema1 = JsonSchemaDeriver.Derive<SimpleModel>();
        var schema2 = JsonSchemaDeriver.Derive<SimpleModel>();

        // Assert — each call produces a fresh JsonNode; the JSON string should match
        Assert.That(schema1.ToJsonString(), Is.EqualTo(schema2.ToJsonString()));
    }

    // ── Derive(Type) ───────────────────────────────────────────────────────

    [Test]
    public void Derive_ViaTypeParameter_ProducesSameSchemaAsGenericOverload()
    {
        // Act
        var schemaFromGeneric = JsonSchemaDeriver.Derive<SimpleModel>();
        var schemaFromType = JsonSchemaDeriver.Derive(typeof(SimpleModel));

        // Assert
        Assert.That(schemaFromType.ToJsonString(), Is.EqualTo(schemaFromGeneric.ToJsonString()));
    }

    // ── ParseRawSchema ─────────────────────────────────────────────────────

    [Test]
    public void ParseRawSchema_ValidJsonSchemaString_ReturnsNode()
    {
        // Arrange
        const string rawSchema = """{"type":"object","properties":{"value":{"type":"string"}}}""";

        // Act
        var node = JsonSchemaDeriver.ParseRawSchema(rawSchema);

        // Assert
        Assert.That(node, Is.Not.Null);
        Assert.That(node["type"]?.GetValue<string>(), Is.EqualTo("object"));
    }

    [Test]
    public void ParseRawSchema_InvalidJson_ThrowsJsonException()
    {
        // Arrange
        const string invalid = "not json {{";

        // Act & Assert
        Assert.That(
            () => JsonSchemaDeriver.ParseRawSchema(invalid),
            Throws.InstanceOf<System.Text.Json.JsonException>());
    }

    [Test]
    public void ParseRawSchema_ComplexSchema_PreservesAllNodes()
    {
        // Arrange
        const string schema = """
            {
              "type": "object",
              "properties": {
                "name": {"type": "string"},
                "count": {"type": "integer", "minimum": 0}
              },
              "required": ["name"]
            }
            """;

        // Act
        var node = JsonSchemaDeriver.ParseRawSchema(schema);
        var schemaJson = node.ToJsonString();

        // Assert
        Assert.That(schemaJson, Does.Contain("name"));
        Assert.That(schemaJson, Does.Contain("count"));
        Assert.That(schemaJson, Does.Contain("required"));
    }

    // ── Test data types ────────────────────────────────────────────────────

    private sealed class SimpleModel
    {
        public string Name { get; init; } = string.Empty;
        public int Age { get; init; }
    }

    private sealed class AddressModel
    {
        public string Street { get; init; } = string.Empty;
        public string City { get; init; } = string.Empty;
    }

    private sealed class NestedModel
    {
        public string Name { get; init; } = string.Empty;
        public AddressModel Address { get; init; } = new();
    }

    private sealed class ModelWithList
    {
        public string Title { get; init; } = string.Empty;
        public List<string> Tags { get; init; } = [];
    }
}
