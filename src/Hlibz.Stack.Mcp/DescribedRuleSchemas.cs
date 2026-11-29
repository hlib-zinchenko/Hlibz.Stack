using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;

using Hlibz.UseCases;

namespace Hlibz.Stack.Mcp;

/// <summary>
/// Writes the <see cref="IDescribedRule"/>s on a tool's parameters (<c>[SingleLine]</c>) into its
/// input schema, as Hlibz.OpenApi.UseCases writes them into the OpenAPI documents: the JSON Schema
/// keywords, and each sentence as its own paragraph of <c>description</c>. Tools take plain
/// arguments, not the use case, so a parameter repeats its use case property's rule.
/// </summary>
/// <remarks>
/// Microsoft.Extensions.AI writes DataAnnotations' own attributes on a parameter (<c>[MaxLength]</c>,
/// <c>[RegularExpression]</c>, ...) itself, but its <c>TransformSchemaNode</c> gets no attribute
/// provider for a parameter's schema, so a custom rule has to be written once the tool exists.
/// </remarks>
internal static class DescribedRuleSchemas
{
    private const string ParagraphBreak = "\n\n";

    /// <summary>Writes the rules on <paramref name="method"/>'s parameters into <paramref name="tool"/>'s input schema.</summary>
    /// <param name="tool">The tool <paramref name="method"/> was made into.</param>
    /// <param name="method">The tool's method.</param>
    /// <returns>The tool.</returns>
    public static McpServerTool Describe(McpServerTool tool, MethodInfo method)
    {
        if (JsonNode.Parse(tool.ProtocolTool.InputSchema.GetRawText()) is not JsonObject schema
            || schema["properties"] is not JsonObject properties)
        {
            return tool;
        }

        bool described = false;
        foreach (ParameterInfo parameter in method.GetParameters())
        {
            if (parameter.Name is not { } name || properties[name] is not JsonObject property)
            {
                continue;
            }

            foreach (IDescribedRule rule in parameter.GetCustomAttributes(inherit: true).OfType<IDescribedRule>())
            {
                RuleDescription description = new();
                rule.Describe(description);
                Write(property, description);
                described = true;
            }
        }

        if (described)
        {
            tool.ProtocolTool.InputSchema = JsonElement.Parse(schema.ToJsonString());
        }

        return tool;
    }

    private static void Write(JsonObject schema, RuleDescription rule)
    {
        Set(schema, "pattern", rule.Pattern);
        Set(schema, "minLength", rule.MinLength);
        Set(schema, "maxLength", rule.MaxLength);
        Set(schema, "minimum", rule.Minimum);
        Set(schema, "maximum", rule.Maximum);
        Set(schema, "exclusiveMinimum", rule.ExclusiveMinimum);
        Set(schema, "exclusiveMaximum", rule.ExclusiveMaximum);
        Set(schema, "minItems", rule.MinItems);
        Set(schema, "maxItems", rule.MaxItems);
        Set(schema, "uniqueItems", rule.UniqueItems);
        if (rule.NotConst is { } value)
        {
            schema["not"] = new JsonObject { ["const"] = value.DeepClone() };
        }

        foreach ((string keyword, JsonNode? keywordValue) in rule.Keywords)
        {
            schema[keyword] = keywordValue?.DeepClone();
        }

        foreach (string text in rule.Texts)
        {
            string? description = schema["description"]?.GetValue<string>();
            if (string.IsNullOrEmpty(description))
            {
                schema["description"] = text;
            }
            else if (!description.Split(ParagraphBreak).Contains(text, StringComparer.Ordinal))
            {
                schema["description"] = description + ParagraphBreak + text;
            }
        }
    }

    private static void Set<T>(JsonObject schema, string keyword, T? value)
        where T : struct
    {
        if (value is { } set)
        {
            schema[keyword] = JsonValue.Create(set);
        }
    }

    private static void Set(JsonObject schema, string keyword, string? value)
    {
        if (value is not null)
        {
            schema[keyword] = value;
        }
    }
}
